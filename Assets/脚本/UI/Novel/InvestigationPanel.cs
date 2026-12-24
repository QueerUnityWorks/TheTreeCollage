using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class NovelScreen
{
    void Investigate()
    {
        SetAuto(false);
        reading.gameObject.SetActive(false);
        investigation.gameObject.SetActive(true);
        RefreshStatus();
    }

    void RefreshStatus()
    {
        var data = PlayerData.Instance;
        if (data)
            status.text = $"第 {data.date + 1} 天     |     体力  {data.steps} / {data.maxSteps}     |     线索  {data.unlockedClues.Count}";
    }


    void Rest()
    {
        player.NextDay();
        RefreshStatus();
    }

    void Difficulty()
    {
        if (!PlayerData.Instance || !PlayerData.Instance.HasSteps)
            Confirm("体力不足", "今天的体力已用尽，是否休息到下一天？", Rest);
        else Open(difficulty);
    }

    void Slots(bool save, string note = null)
    {
        Open(slots);
        slots.title.text = save ? "保存进度" : "读取存档";
        var files = PlayerData.GetSaveSlots();
        int quickSlot = PlayerData.GetNextSaveSlot(files);
        slots.subtitle.text = save ? "SAVE   /   最近保存优先" : "LOAD   /   最近保存优先";
        for (int i = 0; i < files.Length; i++)
        {
            int slot = files[i].number;
            var savedAt = files[i].savedAtUtc;
            var row = slots.rows[i];
            bool exists = savedAt.HasValue;
            row.number.text = slot.ToString("D2");
            row.timestamp.text = savedAt?.ToLocalTime().ToString("yyyy-MM-dd  HH:mm:ss") ?? "空白存档";
            row.timestamp.color = exists ? Paper : Muted;
            Caption(row.use, save ? "保存" : "读取");
            Bind(row.use, () => UseSlot(save, slot));
            Bind(row.delete, () => Confirm("删除存档", $"删除存档 {slot:D2} 后将无法恢复，确定删除吗？", () =>
            {
                File.Delete(PlayerData.GetSaveFilePath(PlayerData.GetSaveNameForSlot(slot)));
                Slots(save, "存档已删除");
            }, () => Slots(save)));
            SetEnabled(row.use, save || exists);
            SetEnabled(row.delete, exists);
        }
        slots.note.text = note ?? (save ? "选择一个位置保存当前进度。" : "选择要继续的故事。");
        slots.quick.gameObject.SetActive(save);
        if (!save) return;
        Caption(slots.quick, $"快速存档  /  {quickSlot:D2}");
        Bind(slots.quick, () => UseSlot(true, quickSlot));
    }

    static void SetEnabled(Button b, bool enabled)
    {
        b.interactable = enabled;
        b.GetComponentInChildren<TextMeshProUGUI>().color = enabled ? Paper : Muted;
    }

    void UseSlot(bool save, int slot)
    {
        void Run()
        {
            if (save)
            {
                PlayerData.Instance.SaveGameSlot(slot);
                Slots(true, $"已保存到位置 {slot:D2}");
            }
            else if (menu) menu.LoadSaveSlot(slot);
            else if (PlayerData.Instance.LoadGameSlot(slot))
            {
                ClosePage();
                story.clueManager.RefreshData();
                player.UpdatePlayerUI();
                RefreshStatus();
                story.RestoreProgress();
            }
            else Slots(false, "无法读取存档");
        }

        if (save && PlayerData.HasSaveSlotFile(slot))
            Confirm("覆盖存档", $"确定覆盖存档 {slot:D2} 吗？", Run, () => Slots(true));
        else if (!save && !menu)
            Confirm("读取存档", "未保存的进度将丢失，是否继续？", Run, () => Slots(false));
        else Run();
    }


    void History(int page = 0)
    {
        var d = PlayerData.Instance;
        int count = Mathf.Min(d.visitedStoryNodeIds.Count, d.storyHistoryIndex + 1);
        Open(journal);
        for (int i = 0; i < journal.entries.Length; i++)
        {
            var entry = journal.entries[i];
            int index = count - page * journal.entries.Length - 1 - i;
            var n = index >= 0 ? story.FindNode(d.visitedStoryNodeIds[index]) : null;
            entry.root.SetActive(n);
            if (!n) continue;
            entry.name.text = n.speakerName;
            entry.body.text = n.dialogueText;
        }
        Pager(journal, page, count, History);
    }

    void Pager(NovelJournal view, int page, int count, System.Action<int> flip)
    {
        int pages = Mathf.Max(1, Mathf.CeilToInt((float)count / view.entries.Length));
        Bind(view.previous, () => flip(page-1));
        Bind(view.next, () => flip(page+1));
        SetEnabled(view.previous, page > 0);
        SetEnabled(view.next, page+1 < pages);
        view.counter.text = $"{page+1}  /  {pages}";
    }

    void Clues(int page = 0)
    {
        var clues = PlayerData.Instance.unlockedClues.FindAll(c => c);
        Open(inventory);
        inventory.subtitle.text = "CLUES   /   " + clues.Count.ToString("D2");
        inventory.empty.SetActive(clues.Count == 0);
        for (int i = 0; i < inventory.entries.Length; i++)
        {
            int index = page * inventory.entries.Length + i;
            var entry = inventory.entries[i];
            entry.root.SetActive(index < clues.Count);
            if (index >= clues.Count) continue;
            var clue = clues[index];
            entry.name.text = clue.clueName;
            entry.icon.sprite = clue.clueImage;
            entry.icon.enabled = clue.clueImage;
            entry.key.SetActive(clue.isKeyClue);
            Bind(entry.open, () => Detail(clue, page));
        }
        Pager(inventory, page, clues.Count, Clues);
    }

    void Detail(ClueSO clue, int page)
    {
        Open(detail, () => Clues(page));
        detail.title.text = clue.clueName;
        detail.subtitle.text = clue.isKeyClue ? "关键线索" : "线索";
        detail.icon.sprite = clue.clueImage;
        detail.icon.enabled = clue.clueImage;
        detail.description.text = clue.clueIntro;
    }
}
