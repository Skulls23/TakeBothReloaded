
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TakeBothReloaded
{
	public class TakeBothBehavior : CampaignBehaviorBase
	{
		private const bool ApplyToClan = true;
		private bool _busy; // To avoid infinite loops when granting perks

		public override void RegisterEvents()
		{
			CampaignEvents.PerkOpenedEvent.AddNonSerializedListener(this, OnPerkOpened);
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
		}

		public override void SyncData(IDataStore dataStore) { }

		private bool IsEligible(Hero hero)
		{
			if(hero == null)
				return false;
			if(hero == Hero.MainHero)
				return true;

			return ApplyToClan && hero.Clan == Clan.PlayerClan;
		}

		private void OnPerkOpened(Hero hero, PerkObject perk)
		{
			if(_busy || !IsEligible(hero))
				return;

			GrantAlternative(hero, perk);
		}

		private void GrantAlternative(Hero hero, PerkObject perk)
		{
			PerkObject alt = perk.AlternativePerk;

			if(alt == null || hero.GetPerkValue(alt))
				return;

			_busy = true;
			try
			{
				hero.HeroDeveloper.AddPerk(alt);
			}
			finally
			{
				_busy = false;
			}
		}

		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			foreach(Hero hero in Hero.AllAliveHeroes)
			{
				if(!IsEligible(hero))
					continue;

				foreach (PerkObject perk in PerkObject.All)
				{
					if (hero.GetPerkValue(perk))
						GrantAlternative(hero, perk);
				}
			}
		}
	}
}