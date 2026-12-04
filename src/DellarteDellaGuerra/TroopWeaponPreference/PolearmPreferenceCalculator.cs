using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.TroopWeaponPreference
{
    public class PolearmPreferenceCalculator : AgentStatCalculateModel
    {
        private readonly AgentStatCalculateModel _model;

        public PolearmPreferenceCalculator(AgentStatCalculateModel model)
        {
            _model = model;
        }


        public override bool CanAgentRideMount(Agent agent, Agent targetMount) => _model.CanAgentRideMount(agent, targetMount);

        public override float GetBreatheHoldMaxDuration(Agent agent, float baseBreatheHoldMaxDuration) => _model.GetBreatheHoldMaxDuration(agent, baseBreatheHoldMaxDuration);

        public override float GetDifficultyModifier() => _model.GetDifficultyModifier();

        public override float GetDismountResistance(Agent agent) => _model.GetDismountResistance(agent);

        public override float GetEquipmentStealthBonus(Agent agent) => _model.GetEquipmentStealthBonus(agent);
        public override float GetKnockBackResistance(Agent agent) => _model.GetKnockBackResistance(agent);

        public override float GetKnockDownResistance(Agent agent, StrikeType strikeType = StrikeType.Invalid) => _model.GetKnockDownResistance(agent, strikeType);

        public override float GetSneakAttackMultiplier(Agent agent, WeaponComponentData weapon) => _model.GetSneakAttackMultiplier(agent, weapon);

        public override float GetWeaponDamageMultiplier(Agent agent, WeaponComponentData weapon) => _model.GetWeaponDamageMultiplier(agent, weapon);

        public override void InitializeAgentStats(Agent agent, Equipment spawnEquipment, AgentDrivenProperties agentDrivenProperties, AgentBuildData agentBuildData) => _model.InitializeAgentStats(agent, spawnEquipment,
            agentDrivenProperties, agentBuildData);

        public override void UpdateAgentStats(Agent agent, AgentDrivenProperties agentDrivenProperties) => _model.UpdateAgentStats(agent, agentDrivenProperties);


        public void SetPrefStat(Agent agent, AgentDrivenProperties agentDrivenProperties)
        {
            Mission mission = Mission.Current;

            _model.UpdateAgentStats(agent, agentDrivenProperties);
            if (agent.IsHuman && agent.HasSpearCached && !agent.HasMount)
            {
                agentDrivenProperties.AiWeaponFavorMultiplierPolearm = 1;
                agentDrivenProperties.AiWeaponFavorMultiplierMelee = 1;
                for (EquipmentIndex i = EquipmentIndex.WeaponItemBeginSlot; i < EquipmentIndex.ExtraWeaponSlot; i++)
                {
                    MissionWeapon weapon = agent.Equipment[i];

                    if (!weapon.IsEmpty && !weapon.HasAnyUsageWithWeaponClass(WeaponClass.Javelin) && weapon.CurrentUsageItem.IsPolearm)
                    {
                        try
                        {
                            int nearbyEnemyDismounted = mission.GetNearbyEnemyAgents(agent.Position.AsVec2, 0.5f, agent.Team, new MBList<Agent>()).Count(a => !a.HasMount);
                            int nearbyEnemyMounted = mission.GetNearbyEnemyAgents(agent.Position.AsVec2, 50, agent.Team, new MBList<Agent>()).Count(a => a.HasMount);

                            if (mission.IsFieldBattle || mission.IsSallyOutBattle || mission.IsNavalRaidBattle)
                            {
                                agentDrivenProperties.AiWeaponFavorMultiplierPolearm = 5f;
                            }
                            else if (mission.IsSiegeBattle)
                            {
                                agentDrivenProperties.AiWeaponFavorMultiplierPolearm = 0.5f;
                            }
                            else if (mission.IsNavalBattle)
                            {
                                agentDrivenProperties.AiWeaponFavorMultiplierPolearm = 1f;
                            }
                            else if (MapEvent.PlayerMapEvent != null && MapEvent.PlayerMapEvent.IsHideoutBattle)
                            {
                                agentDrivenProperties.AiWeaponFavorMultiplierPolearm = 1f;
                            }
                            else if (CampaignMission.Current?.Location?.StringId == "arena")
                            {
                                agentDrivenProperties.AiWeaponFavorMultiplierPolearm = 2f;
                            }
                            else
                            {
                                agentDrivenProperties.AiWeaponFavorMultiplierPolearm = 1f;
                            }

                            // Execute only if the agent is wielding a polearm.
                            if (nearbyEnemyDismounted > nearbyEnemyMounted && !agent.WieldedWeapon.IsEmpty && agent.WieldedWeapon.CurrentUsageItem.IsPolearm)
                            {
                                // Set the agent's sidearm preference multiplier if there are more dismounted enemies than mounted enemies nearby.
                                agentDrivenProperties.AiWeaponFavorMultiplierMelee = (nearbyEnemyDismounted - nearbyEnemyMounted) * 20;
                            }

                            // Ensure that the agent always prefers ranged weapons first.
                            agentDrivenProperties.AiWeaponFavorMultiplierRanged = MathF.Max(agentDrivenProperties.AiWeaponFavorMultiplierPolearm, agentDrivenProperties.AiWeaponFavorMultiplierMelee);
                        }
                        catch (Exception ex)
                        {
                            InformationManager.DisplayMessage(new InformationMessage(ex.ToString()));
                        }
                    }
                }
            }
        }

    }

}
