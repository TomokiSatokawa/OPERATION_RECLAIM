namespace InGame.Common
{
    /// <summary>
    /// 攻撃側と被弾側の所属からダメージが通るかを判定する。
    /// </summary>
    internal static class DamageRules
    {
        public static bool CanDamage(TeamType attacker, TeamType target)
        {
            // None は所属なしのため、None 同士も味方扱いしない。
            return attacker == TeamType.None || attacker != target;
        }
    }
}
