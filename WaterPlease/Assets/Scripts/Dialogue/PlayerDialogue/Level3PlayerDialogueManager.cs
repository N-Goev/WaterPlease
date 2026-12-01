public class Level3PlayerDialogueManager : PlayerDialogueManager
{
    protected override void OnNPCReachedTable(NPCReachedTableEvent nPCReachedTableEvent)
    {
        switch (dialogueProgress)
        {
            case 0:
                dialogueProgress++;
                StartPlayerDialogueFade(0, 3); //--- PLAYER DIALOGUE LINE 1---//
                break;
            case 1:
                dialogueProgress++;
                StartPlayerDialogueFade(1, 3); //--- PLAYER DIALOGUE LINE 2---//
                break;
            case 4:
                dialogueProgress++;
                StartPlayerDialogueFade(3, 3); //--- PLAYER DIALOGUE LINE 4---//
                break;
            case 7:
                dialogueProgress++;
                StartPlayerDialogueFade(6, 3); //--- PLAYER DIALOGUE LINE 7---//
                break;
            case 9:
                dialogueProgress++;
                StartPlayerDialogueFade(8, 3); //--- PLAYER DIALOGUE LINE 9---//
                break;
            default:
                break;
        }
    }

    protected override void OnNPCClicked(NPCClickedEvent nPCClickedEvent)
    {
        switch (dialogueProgress)
        {
            case 2:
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
                StartPlayerDialogueWithDelayAndFade(2, 1.5f, 4f); //--- PLAYER DIALOGUE LINE 3---//
                break;
            case 5:
                dialogueProgress++;
                StartPlayerDialogueWithDelayAndFade(4, 1.5f, 5f); //--- PLAYER DIALOGUE LINE 5---//
                break;
            case 10:
                dialogueProgress++;
                StartPlayerDialogueWithDelayAndFade(9, 1.5f, 5f); //--- PLAYER DIALOGUE LINE 10---//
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

    protected override void OnDocumentClosed()
    {
        switch (dialogueProgress)
        {
            case 8:
                dialogueProgress++;
                StartPlayerDialogueFade(7, 3); //--- PLAYER DIALOGUE LINE 8---//
                break;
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
            case < 4 when dialogueProgress > 1:
                dialogueProgress = 4;
                StopPlayerDialogue();
                break;
            case < 7 when dialogueProgress > 4:
                dialogueProgress = 7;
                StopPlayerDialogue();
                break;
            case < 9 when dialogueProgress > 7:
                dialogueProgress = 9;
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
            case 5:
            case 6:
                if (regionButtonClickedEvent.Region == MapRegion.NorthNedschee)
                {
                    dialogueProgress = 7;
                    StartPlayerDialogueWithDelayAndFade(5, 1f, 4f); //--- PLAYER DIALOGUE LINE 6---//
                }
                break;
            default:
                break;
        }
    }
}
