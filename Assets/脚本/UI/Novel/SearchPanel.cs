using UnityEngine;
using UnityEngine.UI;

public sealed partial class NovelScreen
{
    [SerializeField] SpriteRenderer field;
    [SerializeField] Button pause;

    void BindSearch()
    {
        FitField();
        round.TargetSpawned += StyleTarget;
        round.onRoundEnded.AddListener(Settle);
        Bind(intro.action, StartSearch);
        Bind(result.action, round.settlementUI.BackToGameScene);
    }

    void FitField()
    {
        var cam = Camera.main;
        float h = 2 * cam.orthographicSize;
        field.transform.localScale = Vector3.one * Mathf.Max(h / field.sprite.bounds.size.y, h * cam.aspect / field.sprite.bounds.size.x);
    }

    void StyleTarget(WhackTarget target)
    {
        var cam = Camera.main;
        var point = cam.WorldToViewportPoint(target.transform.position);
        point.x = Mathf.Clamp(point.x, .07f, .93f);
        point.y = Mathf.Clamp(point.y, .09f, .79f);
        target.transform.position = cam.ViewportToWorldPoint(point);
        target.Owner = round;
    }

    void SearchStart()
    {
        Open(intro, round.settlementUI.BackToGameScene);
        intro.description.text = $"限时 {round.roundDuration:0} 秒，超过 {round.currentConfig.rewardScoreThreshold} 分有机会获得新线索。";
    }

    void StartSearch()
    {
        ClosePage();
        round.StartRound();
    }

    void TogglePause()
    {
        round.TogglePauseGame();
        Caption(pause, round.IsPaused ? "继续" : "暂停");
    }

    void UpdateSearch()
    {
        FitField();
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1)) Settings();
        else if (Input.GetKeyDown(KeyCode.Space) && round.IsPlaying) TogglePause();
    }


    void Settle()
    {
        Open(result, round.settlementUI.BackToGameScene);
        result.description.text = $"本轮  {round.roundScore}     /     最高  {round.highScore}";
    }

    void OnDestroy()
    {
        if (story)
        {
            story.NodeShown -= Present;
            story.StoryClosed -= Investigate;
        }
        if (round)
        {
            round.TargetSpawned -= StyleTarget;
            round.onRoundEnded.RemoveListener(Settle);
        }
    }
}
