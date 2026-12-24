using UnityEngine;
using UnityEngine.EventSystems;

// 환생 화면의 여신. 상황에 맞는 대사를 말풍선으로 띄우고, 누르면 대답한다
public class UI_Goddess : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private UI_SpeechBubble _speechBubble;
    [SerializeField] private GoddessSpeechTableSO _localSpeechTable;

    private ISpeechTable<GoddessSituation> _speechTable;

    private void Awake()
    {
        GameData gameData = PlayerDataManager.GameData;
        _speechTable = gameData != null && gameData.HasGoddessSpeeches
            ? gameData
            : (ISpeechTable<GoddessSituation>)_localSpeechTable;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Say(GoddessSituation.Tapped);
    }

    public void Say(GoddessSituation situation)
    {
        if (!SpeechPicker.TryPick(_speechTable, situation, out string line)) return;

        _speechBubble.Show(line);
    }
}
