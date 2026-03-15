// CSV 转 events.js 工具
// 用法: node config/csv2events.js
// 读取 config/event.csv，输出 events.js

const fs = require('fs');
const path = require('path');

const CSV_PATH = path.join(__dirname, 'event.csv');
const OUTPUT_PATH = path.join(__dirname, '..', 'events.js');

function parseCSV(text) {
    const rows = [];
    let current = '';
    let inQuotes = false;
    let row = [];

    for (let i = 0; i < text.length; i++) {
        const ch = text[i];
        if (inQuotes) {
            if (ch === '"' && text[i + 1] === '"') {
                current += '"';
                i++;
            } else if (ch === '"') {
                inQuotes = false;
            } else {
                current += ch;
            }
        } else {
            if (ch === '"') {
                inQuotes = true;
            } else if (ch === ',') {
                row.push(current.trim());
                current = '';
            } else if (ch === '\n' || ch === '\r') {
                if (ch === '\r' && text[i + 1] === '\n') i++;
                row.push(current.trim());
                current = '';
                if (row.some(c => c !== '')) rows.push(row);
                row = [];
            } else {
                current += ch;
            }
        }
    }
    row.push(current.trim());
    if (row.some(c => c !== '')) rows.push(row);
    return rows;
}

function parseAttr(str) {
    if (!str || str.trim() === '') return null;
    // 格式: [[0,5],[1,2]] 或 [0,5],[1,2]
    let s = str.trim();
    // 标准化: 确保最外层有 []
    if (!s.startsWith('[[')) {
        s = '[' + s + ']';
    }
    try {
        const pairs = JSON.parse(s);
        const effect = {};
        for (const pair of pairs) {
            if (Array.isArray(pair) && pair.length === 2) {
                effect[String(pair[0])] = pair[1];
            }
        }
        return Object.keys(effect).length > 0 ? effect : null;
    } catch (e) {
        console.warn('属性解析失败:', str, e.message);
        return null;
    }
}

function convert() {
    if (!fs.existsSync(CSV_PATH)) {
        console.error('找不到 CSV 文件:', CSV_PATH);
        process.exit(1);
    }

    const text = fs.readFileSync(CSV_PATH, 'utf-8');
    const rows = parseCSV(text);

    // 前4行是元信息，第5行起是数据
    // 列索引 (第3行 field names):
    // 0:id, 1:type, 2:desc, 3:resultdesc, 4:option1attr
    // 5:option1desc, 6:option2desc, 7:option3desc
    // 8:result1desc, 9:result2desc, 10:result3desc
    // 11:option1attr, 12:option2attr, 13:option3attr
    const dataRows = rows.slice(4);

    const events = [];

    for (const row of dataRows) {
        const id = row[0];
        const type = parseInt(row[1]);
        const desc = row[2] || '';

        if (!id || !type || !desc) continue;

        const event = {
            id: id,
            type: type,
            content: desc
        };

        if (type === 1) {
            // 无选项事件: 单个结果
            const resultDesc = row[3] || '';
            const effect = parseAttr(row[4]);
            const result = { text: resultDesc };
            if (effect) result.effect = effect;
            event.results = [result];
        } else if (type === 2) {
            // 有选项事件
            const options = [];
            for (let i = 0; i < 3; i++) {
                const optDesc = row[5 + i];      // option1desc, option2desc, option3desc
                const resDesc = row[8 + i];       // result1desc, result2desc, result3desc
                const attrStr = row[11 + i];      // option1attr, option2attr, option3attr

                if (!optDesc || optDesc === '') continue;

                const effect = parseAttr(attrStr);
                const result = { text: resDesc || '' };
                if (effect) result.effect = effect;

                options.push({
                    text: optDesc,
                    results: [result]
                });
            }
            event.options = options;
        }

        events.push(event);
    }

    // 输出为 events.js
    const header = [
        '// 事件数据 - 由 csv2events.js 从 config/event.csv 自动生成',
        '// type 1: 无选项事件(直接出结果), type 2: 有选项事件(玩家选择后出结果)',
        '// effect 中的 key 是属性id，参见 attributes.js',
    ].join('\n');

    const output = header + '\nvar EVENT_DATA = ' + JSON.stringify(events, null, 4) + ';\n';
    fs.writeFileSync(OUTPUT_PATH, output, 'utf-8');

    console.log('转换完成!');
    console.log('  输入: ' + CSV_PATH);
    console.log('  输出: ' + OUTPUT_PATH);
    console.log('  共 ' + events.length + ' 个事件 (type1: ' + events.filter(e => e.type === 1).length + ', type2: ' + events.filter(e => e.type === 2).length + ')');
}

convert();
