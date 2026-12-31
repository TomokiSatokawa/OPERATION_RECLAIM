namespace InGame.Quest
{
    /// <summary>
    /// Questを完了させる操作または条件を表すenum
    /// </summary>
    public enum QuestCompleteEvent
    {
        Distance = 0,
        Move = 1,
        Look = 2,
        Dash = 3,
        Crouch = 4,
        Attack = 5,
        Reload = 6,
        Interact = 7,
        CommandWindowOpened = 8,
        AllySelected = 9,
        CommandSelected = 10,
        DestinationSelected = 11,
        SecuritySwitchOff = 12,
        BrakedSecurityCamera = 13,
        LaserZoneDeactivated = 14,
    }
}
