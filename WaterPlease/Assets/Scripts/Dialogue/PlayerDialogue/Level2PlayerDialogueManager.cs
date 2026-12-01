public class Level2PlayerDialogueManager : PlayerDialogueManager
{
    protected override void OnNPCReachedTable(NPCReachedTableEvent nPCReachedTableEvent)
    {
        switch (dialogueProgress)
        {
            case 0:
                if (nPCReachedTableEvent.NPCScriptableObject.Surname == "Schuitenmaker")
                {
                    dialogueProgress++;
                    StartPlayerDialogueFade(0, 4); //--- PLAYER DIALOGUE LINE 1---//
                }
                break;
            case 2:
                dialogueProgress++;
                StartPlayerDialogueFade(2, 2); //--- PLAYER DIALOGUE LINE 3---//
                break;
            case 4:
                dialogueProgress++;
                StartPlayerDialogueFade(4, 4); //--- PLAYER DIALOGUE LINE 5---//
                break;
            default:
                break;
        }
    }

    protected override void OnNPCClicked(NPCClickedEvent nPCClickedEvent)
    {
        switch (dialogueProgress)
        {
            case 5:
                dialogueProgress++;
                StopPlayerDialogue();
                break;

            default:
                break;
        }
    }

    protected override void OnNPCDialogueFinished(NPCDialogueFinishedEvent npcDialogueFinishedEvent)
    {
        switch (dialogueProgress)
        {
            case 3:
                dialogueProgress++;
                StartPlayerDialogueWithDelayAndFade(3, 1f, 4); //--- PLAYER DIALOGUE LINE 4---//
                break;
            case 6:
                dialogueProgress++;
                StartPlayerDialogueWithDelayAndFade(5, 1f, 5); //--- PLAYER DIALOGUE LINE 6---//
                break;
            default:
                break;
        } 
    }

    protected override void OnDocumentOpened()
    {
        switch (dialogueProgress)
        {
            default:
                break;
        }
    }

    protected override void OnMonitorOpened()
    {
        switch (dialogueProgress)
        {
            default:
                break;
        }
    }

    protected override void OnDocumentClosed()
    {
        switch (dialogueProgress)
        {
            case 1:
                dialogueProgress++;
                StartPlayerDialogueFade(1, 4); //--- PLAYER DIALOGUE LINE 2---//
                break;
            case 3:
                dialogueProgress++;
                StartPlayerDialogueFade(3, 4); //--- PLAYER DIALOGUE LINE 4---//
                break;
            default:
                break;
        }
    }

    protected override void OnMonitorClosed()
    {
        switch (dialogueProgress)
        {
            default:
                break;
        }
    }

    protected override void OnDocumentStamped(DocumentStampedEvent documentStampedEvent)
    {
        switch (dialogueProgress)
        {
            case (< 2) when dialogueProgress > 0:
                dialogueProgress = 2;
                StopPlayerDialogue();
                break;
            case (< 4) when dialogueProgress > 2:
                dialogueProgress = 4;
                StopPlayerDialogue();
                break;
            default:
                break;
        }
    }
    protected override void OnRegionWeatherClicked(RegionButtonClickedEvent regionButtonClickedEvent)
    {
        switch (dialogueProgress)
        {
            default:
                break;
        }
    }
}
