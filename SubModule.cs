using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.CampaignSystem;


/*
 * TakeBothReloaded
 * Version 1.5.7
 * Made by: Skulls
 *
 * This mod allows the player and optionally all clan heroes to take both perks in a perk pair.
 * It's supposed to be compatible with other mods that add new perks, as long as they use the standard system of perk pairs.
 */
namespace TakeBothReloaded
{
	public class SubModule : MBSubModuleBase
	{
		protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
		{
			base.OnGameStart(game, gameStarterObject);

			if(game.GameType is Campaign && gameStarterObject is CampaignGameStarter starter)
			{
				starter.AddBehavior(new TakeBothBehavior());
			}
		}
	}
}