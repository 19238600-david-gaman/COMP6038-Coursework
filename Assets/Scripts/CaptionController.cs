using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text.RegularExpressions;
using Whisper;
using Whisper.Utils;
using System.Threading.Tasks;

public class CaptionController : MonoBehaviour
{
    public WhisperManager whisper;
    public MicrophoneRecord microphoneRecord;
    public TMP_Text captionText;
    public GameObject captionLine;
    public LayoutElement captionLayout;
    public bool filterProfanity;

    public float maxWidth = 1378f;
    public float hideAfterSeconds = 5f;

    public GameObject listeningChip;
    public GameObject pausedChip;
    public GameObject errorChip;
    public UIManager ui;

    private WhisperStream stream;
    private bool ready;
    private float lastCaptionTime;

    private async void Start()
    {
        HideCaption();
        ShowChips(false, false, false);

#if UNITY_ANDROID && !UNITY_EDITOR
        if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone))
            UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Microphone);
#endif

        await SetupStream();
    }

    private async Task SetupStream()
    {
        stream = await whisper.CreateStream(microphoneRecord);
        if (stream == null)
        {
            ShowError();
            return;
        }

        stream.OnResultUpdated += OnResult;
        stream.OnSegmentUpdated += OnSegment;
        ready = true;
    }

    private void Update()
    {
        if (captionLine.activeSelf && Time.time - lastCaptionTime > hideAfterSeconds)
        {
            HideCaption();
        }
    }

    private void OnResult(string result)
    {
        ShowCaption(Clean(result));
    }

    private void OnSegment(WhisperResult segment)
    {
        ShowCaption(Clean(segment.Result));
    }

    private void ShowCaption(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return;

        captionLine.SetActive(true);
        captionText.text = text;
        float textWidth = captionText.GetPreferredValues(text).x;
        captionLayout.preferredWidth = Mathf.Min(textWidth, maxWidth);
        lastCaptionTime = Time.time;
    }

    private void HideCaption()
    {
        captionText.text = "";
        captionLine.SetActive(false);
    }

    private string Clean(string text)
    {
        if (!filterProfanity) return text;
        return Regex.Replace(text, "fuck|shit|bitch|cunt|dick", "****", RegexOptions.IgnoreCase);
    }

    private void ShowChips(bool listening, bool paused, bool error)
    {
        if (listeningChip != null) listeningChip.SetActive(listening);
        if (pausedChip != null) pausedChip.SetActive(paused);
        if (errorChip != null) errorChip.SetActive(error);
    }

    private void ShowError()
    {
        ShowChips(false, false, true);
        ui.ShowConnectionError();
    }

    public void StartCaptions()
    {
        if (!ready)
        {
            ShowError();
            return;
        }
        HideCaption();
        stream.StartStream();
        microphoneRecord.StartRecord();
        ShowChips(true, false, false);
    }

    public void PauseCaptions()
    {
        microphoneRecord.StopRecord();
        ShowChips(false, true, false);
    }

    public void ResumeCaptions()
    {
        stream.StartStream();
        microphoneRecord.StartRecord();
        ShowChips(true, false, false);
    }

    public void StopCaptions()
    {
        microphoneRecord.StopRecord();
        HideCaption();
        ShowChips(false, false, false);
    }

    public async void RetryCaptions()
    {
        if (!ready)
        {
            if (!whisper.IsLoaded)
            {
                await whisper.InitModel();
            }
            await SetupStream();
        }

        if (ready)
        {
            ShowChips(false, false, false);
            ui.ShowStart();
        }
    }

    public void SetLanguage(int index)
    {
        whisper.language = index == 0 ? "en" : "es";
    }
}