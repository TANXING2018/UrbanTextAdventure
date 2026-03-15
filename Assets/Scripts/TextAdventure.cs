using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextAdventure : MonoBehaviour
{
    public System.Action<string> onLog; // callback for log output
    public System.Action<int> onChoice; // callback for choice selection

    private class Player
    {
        public int hp = 100;
        public int stamina = 50;
        public int cold = 0;
        public bool IsAlive => hp > 0;
    }

    [System.Serializable]
    private class GameEvent
    {
        public string description;
        public int temperature;
        public Dictionary<string, int> result;
        public List<Option> options;
    }

    [System.Serializable]
    private class Option
    {
        public string text;
        public Dictionary<string, int> result;
    }

    private Player player;
    private List<GameEvent> events;
    private int currentRound = 0;
    private bool isChoicePending = false;
    private int selectedChoiceIndex = -1;

    public void Begin()
    {
        LoadEventsFromJson();
        player = new Player();
        currentRound = 0;
        StartCoroutine(GameLoop());
    }

    private IEnumerator GameLoop()
    {
        while (player.IsAlive && currentRound < 10)
        {
            currentRound++;
            Log($"---- 回合 {currentRound} ----");
            player.hp -= 5;
            player.cold = Mathf.Max(0, player.cold - 1);

            var ev = events[UnityEngine.Random.Range(0, events.Count)];
            yield return RunEvent(ev);

            if (!player.IsAlive)
                break;
        }

        if (player.IsAlive)
            Log("游戏结束：阶段完成，准备重生/重玩。");
        else
            Log("游戏结束：你死亡了。");
    }

    private void Log(string text)
    {
        if (onLog != null)
            onLog(text);
        else
            Debug.Log(text);
    }

    void LoadEventsFromJson()
    {
        TextAsset jsonText = Resources.Load<TextAsset>("game_events");
        if (jsonText != null)
        {
            try
            {
                // Unity's JsonUtility doesn't support Dictionary. We'll use a helper class or assume the JSON structure matches.
                // Ideally we'd parse the Dictionary<string, int> manually if we were doing this manually.
                // For this prototype, we'll rely on the JSON being simple or use a fallback.
                // Since we can't easily deserialize Dictionary<string, int> in pure Unity JsonUtility without a wrapper,
                // we will try to deserialize a wrapper class or just load the text and use a simple parser?
                // Let's stick to the simplest: Newtonsoft.Json is standard in Unity but requires package.
                // Let's assume the user might have Newtonsoft.Json. If not, this will fail gracefully.

                // Attempt using Newtonsoft.Json if available (it's common)
                // If this fails, we fall back.
                events = Newtonsoft.Json.JsonConvert.DeserializeObject<List<GameEvent>>(jsonText.text);
                if (events != null) Log($"成功加载了 {events.Count} 个事件。");
                else throw new System.Exception("JSON 解析结果为空");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"JSON 解析失败，回退到硬编码事件: {e.Message}");
                BuildSampleEvents(); // Fallback
            }
        }
        else
        {
            Debug.LogError("找不到 game_events.json，回退到硬编码事件。");
            BuildSampleEvents();
        }
    }

    void BuildSampleEvents()
    {
        events = new List<GameEvent>();

        events.Add(new GameEvent
        {
            description = "在街角捡到一张旧钞票",
            result = new Dictionary<string, int>()
        });

        events.Add(new GameEvent
        {
            description = "遇到一位慈善家给了你一些食物",
            options = new List<Option>
            {
                new Option { text = "感谢并吃掉食物", result = new Dictionary<string,int>{{"hp",10}} },
                new Option { text = "把食物留给别人", result = new Dictionary<string,int>{{"hp",5}} },
            }
        });

        events.Add(new GameEvent
        {
            description = "夜里气温骤降",
            temperature = 5,
            result = new Dictionary<string, int>()
        });

        events.Add(new GameEvent
        {
            description = "有人给了你一本旧书",
            result = new Dictionary<string, int>{{"cold",3}}
        });
    }

    private IEnumerator RunEvent(GameEvent ev)
    {
        Log(ev.description);

        // Check for player choice vs random event
        if (ev.options != null && ev.options.Count > 0)
        {
            // In a real game, we'd wait for UI input here.
            // For this prototype, we'll simulate a random choice after a delay
            // to show how the coroutine "waits".
            // This line simulates the player taking time to read/choose.
            yield return new WaitForSeconds(1.0f);

            var opt = ev.options[UnityEngine.Random.Range(0, ev.options.Count)];
            Log($"选项: {opt.text}");
            ApplyResult(opt.result);
        }
        else
        {
            ApplyResult(ev.result);
        }

        if (ev.temperature != 0 && player.cold < ev.temperature)
        {
            Log("御寒能力不足，被冻死了！");
            player.hp = 0;
        }

        Log($"属性: 生命={player.hp}, 御寒={player.cold}, 体力={player.stamina}");
    }

    private void ApplyResult(Dictionary<string, int> result)
    {
        if (result != null)
        {
            if (result.ContainsKey("hp")) player.hp += result["hp"];
            if (result.ContainsKey("cold")) player.cold += result["cold"];
        }
    }
}