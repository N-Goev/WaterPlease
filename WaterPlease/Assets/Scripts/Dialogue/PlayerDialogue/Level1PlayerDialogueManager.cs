public class Level1PlayerDialogueManager : PlayerDialogueManager
{
    protected override void OnNPCReachedTable(NPCReachedTableEvent nPCReachedTableEvent)
    {
        switch (dialogueProgress)
        {
            case 0:
                dialogueProgress++;
                StartPlayerDialogue(0); //--- PLAYER DIALOGUE LINE 1---//
                break;
            case 6:
                dialogueProgress++;
                StartPlayerDialogue(3); //--- PLAYER DIALOGUE LINE 4---//
                break;
            case 10:
                dialogueProgress++;
                StartPlayerDialogue(5); //--- PLAYER DIALOGUE LINE 6---//
                break;
            default:
                break;
        }
    }

    protected override void OnNPCClicked(NPCClickedEvent nPCClickedEvent)
    {
        switch (dialogueProgress)
        {
            case 1:
                dialogueProgress++;
                StopPlayerDialogue();
                break;
            case 7:
                dialogueProgress++;
                StopPlayerDialogue();
                break;
            case 11:
                dialogueProgress++;
                StopPlayerDialogue();
                break;
            default:
                break;
        }
    }

    protected override void OnNPCDialogueFinished(NPCDialogueFinishedEvent npcDialogueFinishedEvent)
    {
        if (dialogueProgress == 2)
        {
            dialogueProgress++;
            StartPlayerDialogueWithDelay(1, 1f); //--- PLAYER DIALOGUE LINE 2---//
        }
    }

    protected override void OnDocumentOpened()
    {
        switch (dialogueProgress)
        {
            case 3:
                dialogueProgress++;
                StopPlayerDialogue();
                break;
            case 7:
                dialogueProgress++;
                StopPlayerDialogue();
                break;
            case 11:
                dialogueProgress++;
                StopPlayerDialogue();
                break;
            default:
                break;
        }
    }

    protected override void OnMonitorOpened()
    {
        switch (dialogueProgress)
        {
            case 13:
                dialogueProgress++;
                StopPlayerDialogue();
                break;
            default:
                break;
        }
    }

    protected override void OnDocumentClosed()
    {
        switch (dialogueProgress)
        {
            case 4:
                dialogueProgress++;
                StartPlayerDialogue(2); //--- PLAYER DIALOGUE LINE 3---//
                break;
            case 8:
                dialogueProgress++;
                StartPlayerDialogue(4); //--- PLAYER DIALOGUE LINE 5---//
                break;
            case 12:
                dialogueProgress++;
                StartPlayerDialogue(6); //---PLAYER DIALOGUE LINE 7---//
                break;
            default:
                break;
        }
    }

    protected override void OnMonitorClosed()
    {
        switch (dialogueProgress)
        {
            case 15:
                dialogueProgress++;
                StopPlayerDialogue();
                break;
            default:
                break;
        }
    }

    protected override void OnDocumentStamped(DocumentStampedEvent documentStampedEvent)
    {
        switch (dialogueProgress)
        {
            case < 6:
                dialogueProgress = 6;
                StopPlayerDialogue();
                break;
            case < 10:
                dialogueProgress = 10;
                StopPlayerDialogue();
                break;
            case < 17:
                dialogueProgress = 17;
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
            case 14: 
                if(regionButtonClickedEvent.Region == MapRegion.SouthLogehen)
                {
                    dialogueProgress++;
                    StartPlayerDialogueWithDelay(7, 1f); //--- PLAYER DIALOGUE LINE 8---//
                }
                break;
            default:
                break;
        }
    }
}
