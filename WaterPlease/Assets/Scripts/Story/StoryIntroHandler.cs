using TMPro;
using UnityEngine;

public class StoryIntroHandler : MonoBehaviour
{
    [SerializeField] private LevelTransition levelTransition;
    [SerializeField] DialogueHandlerBase dialogueHandler;

    [SerializeField] private GameObject[] Slides;
    [SerializeField] private TextMeshProUGUI textBox;
    [TextArea(2,5)]
    [SerializeField] string[] slidesText;


    private int currentSlide = 0;

    private void OnEnable()
    {
        EventBus.Add<LoadLevelInfoEvent>(OnSceneLoad);
    }

    private void OnDisable()
    {
        EventBus.Remove<LoadLevelInfoEvent>(OnSceneLoad);
    }

    private void Awake()
    {
        foreach (GameObject slide in Slides)
        {
            slide.SetActive(false);
        }
    }

    private void OnSceneLoad(LoadLevelInfoEvent loadLevelInfoEvent)
    {
        dialogueHandler.InitNewDialogue(slidesText);

        ContinueToNextSlide();
    }

    public void ContinueToNextSlide()
    {
        if(currentSlide >= Slides.Length)
        {
            levelTransition.BeginTransition();
            Destroy(gameObject);
            return;
        }

        Slides[currentSlide].SetActive(true);
        dialogueHandler.TypeNextLine();

        currentSlide++;
    }
}
