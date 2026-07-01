using CardGameWeaver.Core;
using NUnit.Framework;

namespace CardGameWeaver.Tests.EditMode
{
    public class CardGameWeaverCoreUnitTests
    {
        [Test]
        public void CardExecutionContext_SetResult_StoresPreviousResultAndNamedVariable()
        {
            TestBoard board = CreateTestBoard();
            CardExecutionContext context = board.CreateContext();

            context.SetResult(7, "testResult");

            Assert.AreEqual(7, context.PreviousResult);
            Assert.AreEqual(7, context.Variables[CardGameWeaverConstants.PreviousResultVariable]);
            Assert.AreEqual(7, context.Variables["testResult"]);
        }

        [Test]
        public void CardFunctionChain_DisabledStep_DoesNotChangePreviousResult()
        {
            TestBoard board = CreateTestBoard();
            CardExecutionContext context = board.CreateContext();

            context.SetResult(10, "beforeDisabledStep");

            CardFunctionChain chain = new CardFunctionChain(
                "Disabled Step Test",
                CardFunctionTrigger.Manual);

            chain.Steps.Add(new StoreValueStep(99, "disabledResult")
            {
                Enabled = false
            });

            chain.Execute(context);

            Assert.AreEqual(10, context.PreviousResult);
            Assert.AreEqual(10, context.Variables["beforeDisabledStep"]);
            Assert.IsFalse(context.Variables.ContainsKey("disabledResult"));
        }

        [Test]
        public void CountCardsMatchingFilterStep_CountsCardsWithRequiredTag()
        {
            TestBoard board = CreateTestBoard();
            CardExecutionContext context = board.CreateContext();

            CountCardsMatchingFilterStep step = new CountCardsMatchingFilterStep
            {
                StoreResultAs = "soldierCount",
                Filter = new CardFilter
                {
                    HasTag = "Soldier"
                }
            };

            step.Filter.Zones.Add(ZoneReference.Player(0, "tableau"));

            step.Execute(context);

            Assert.AreEqual(3, context.PreviousResult);
            Assert.AreEqual(3, context.Variables["soldierCount"]);
            Assert.AreEqual(3, context.Variables[CardGameWeaverConstants.PreviousResultVariable]);
        }

        [Test]
        public void CardFilterMatcher_TagFilters_MatchExpectedCards()
        {
            TestBoard board = CreateTestBoard();
            CardExecutionContext context = board.CreateContext();

            CardFilter hasTagFilter = new CardFilter
            {
                HasTag = "Soldier"
            };

            Assert.IsTrue(CardFilterMatcher.Matches(context, board.SoldierOne, hasTagFilter));
            Assert.IsFalse(CardFilterMatcher.Matches(context, board.Captain, hasTagFilter));

            CardFilter hasAnyTagFilter = new CardFilter();
            hasAnyTagFilter.HasAnyTag.Add("Leader");
            hasAnyTagFilter.HasAnyTag.Add("Soldier");

            Assert.IsTrue(CardFilterMatcher.Matches(context, board.SoldierOne, hasAnyTagFilter));
            Assert.IsTrue(CardFilterMatcher.Matches(context, board.Captain, hasAnyTagFilter));

            CardFilter hasAllTagsFilter = new CardFilter();
            hasAllTagsFilter.HasAllTags.Add("Soldier");
            hasAllTagsFilter.HasAllTags.Add("Unit");

            Assert.IsTrue(CardFilterMatcher.Matches(context, board.SoldierOne, hasAllTagsFilter));
            Assert.IsFalse(CardFilterMatcher.Matches(context, board.Captain, hasAllTagsFilter));

            CardFilter doesNotHaveTagFilter = new CardFilter();
            doesNotHaveTagFilter.DoesNotHaveTags.Add("Leader");

            Assert.IsTrue(CardFilterMatcher.Matches(context, board.SoldierOne, doesNotHaveTagFilter));
            Assert.IsFalse(CardFilterMatcher.Matches(context, board.Captain, doesNotHaveTagFilter));
        }

        [Test]
        public void CardFilterMatcher_OwnerAndControllerFilters_MatchExpectedCards()
        {
            TestBoard board = CreateTestBoard();
            CardExecutionContext context = board.CreateContext();

            CardFilter ownerIsActingPlayerFilter = new CardFilter
            {
                OwnerFilterMode = CardPlayerFilterMode.ActingPlayer
            };

            Assert.IsTrue(CardFilterMatcher.Matches(context, board.SoldierOne, ownerIsActingPlayerFilter));
            Assert.IsFalse(CardFilterMatcher.Matches(context, board.EnemyControlledSoldier, ownerIsActingPlayerFilter));

            CardFilter controllerIsActingPlayerFilter = new CardFilter
            {
                ControllerFilterMode = CardPlayerFilterMode.ActingPlayer
            };

            Assert.IsTrue(CardFilterMatcher.Matches(context, board.SoldierOne, controllerIsActingPlayerFilter));
            Assert.IsTrue(CardFilterMatcher.Matches(context, board.EnemyControlledSoldier, controllerIsActingPlayerFilter));

            CardFilter ownerIsSpecificPlayerFilter = new CardFilter
            {
                OwnerFilterMode = CardPlayerFilterMode.SpecificPlayer,
                OwnerPlayerId = 1
            };

            Assert.IsFalse(CardFilterMatcher.Matches(context, board.SoldierOne, ownerIsSpecificPlayerFilter));
            Assert.IsTrue(CardFilterMatcher.Matches(context, board.EnemyControlledSoldier, ownerIsSpecificPlayerFilter));
        }

        [Test]
        public void CardFilterMatcher_MetadataComparisons_MatchExpectedCards()
        {
            TestBoard board = CreateTestBoard();
            CardExecutionContext context = board.CreateContext();

            CardFilter greaterThanFilter = new CardFilter();
            greaterThanFilter.MetadataComparisons.Add(new CardFilterMetadataComparison
            {
                MetadataKey = "coreValue",
                ComparisonType = CardMetadataComparisonType.GreaterThan,
                CompareValue = ValueSource.Constant(3)
            });

            Assert.IsFalse(CardFilterMatcher.Matches(context, board.SoldierOne, greaterThanFilter));
            Assert.IsTrue(CardFilterMatcher.Matches(context, board.Captain, greaterThanFilter));

            CardFilter textEqualsFilter = new CardFilter();
            textEqualsFilter.MetadataComparisons.Add(new CardFilterMetadataComparison
            {
                MetadataKey = "color",
                ComparisonType = CardMetadataComparisonType.Equal,
                CompareValue = ValueSource.Constant("Red")
            });

            Assert.IsTrue(CardFilterMatcher.Matches(context, board.SoldierOne, textEqualsFilter));
            Assert.IsFalse(CardFilterMatcher.Matches(context, board.Captain, textEqualsFilter));

            CardFilter doesNotExistFilter = new CardFilter();
            doesNotExistFilter.MetadataComparisons.Add(new CardFilterMetadataComparison
            {
                MetadataKey = "missingKey",
                ComparisonType = CardMetadataComparisonType.DoesNotExist
            });

            Assert.IsTrue(CardFilterMatcher.Matches(context, board.SoldierOne, doesNotExistFilter));
            Assert.IsTrue(CardFilterMatcher.Matches(context, board.Captain, doesNotExistFilter));
        }

        [Test]
        public void CardFilterMatcher_TagFilters_AreCaseInsensitive()
        {
            TestBoard board = CreateTestBoard();
            CardExecutionContext context = board.CreateContext();

            CardFilter lowerCaseFilter = new CardFilter
            {
                HasTag = "soldier"
            };

            CardFilter upperCaseFilter = new CardFilter
            {
                HasTag = "SOLDIER"
            };

            CardFilter mixedCaseFilter = new CardFilter
            {
                HasTag = "SoLdIeR"
            };

            Assert.IsTrue(CardFilterMatcher.Matches(context, board.SoldierOne, lowerCaseFilter));
            Assert.IsTrue(CardFilterMatcher.Matches(context, board.SoldierOne, upperCaseFilter));
            Assert.IsTrue(CardFilterMatcher.Matches(context, board.SoldierOne, mixedCaseFilter));

            Assert.IsFalse(CardFilterMatcher.Matches(context, board.Captain, lowerCaseFilter));
            Assert.IsFalse(CardFilterMatcher.Matches(context, board.Captain, upperCaseFilter));
            Assert.IsFalse(CardFilterMatcher.Matches(context, board.Captain, mixedCaseFilter));
        }
        private static TestBoard CreateTestBoard()
        {
            GameState state = new GameState();

            CardDefinition soldierDefinition = new CardDefinition("soldier", "Soldier");
            soldierDefinition.Tags.Add("Soldier");
            soldierDefinition.Tags.Add("Unit");
            soldierDefinition.SetMetadata("coreValue", 2);
            soldierDefinition.SetMetadata("color", "Red");

            CardDefinition captainDefinition = new CardDefinition("captain", "Captain");
            captainDefinition.Tags.Add("Leader");
            captainDefinition.Tags.Add("Unit");
            captainDefinition.SetMetadata("coreValue", 5);
            captainDefinition.SetMetadata("color", "Gold");

            state.AddCardDefinition(soldierDefinition);
            state.AddCardDefinition(captainDefinition);

            PlayerState playerZero = new PlayerState(0, "Player Zero");
            PlayerState playerOne = new PlayerState(1, "Player One");

            CardZone playerZeroTableau = new CardZone(
                "tableau",
                "Tableau",
                0,
                ZoneVisibility.Public);

            CardZone playerOneTableau = new CardZone(
                "tableau",
                "Tableau",
                1,
                ZoneVisibility.Public);

            playerZero.AddZone(playerZeroTableau);
            playerOne.AddZone(playerOneTableau);

            state.Players.Add(playerZero);
            state.Players.Add(playerOne);

            CardInstance soldierOne = new CardInstance("soldier_001", "soldier", 0)
            {
                IsFaceUp = true
            };

            CardInstance soldierTwo = new CardInstance("soldier_002", "soldier", 0)
            {
                IsFaceUp = false
            };

            CardInstance captain = new CardInstance("captain_001", "captain", 0)
            {
                IsFaceUp = true
            };

            CardInstance enemyControlledSoldier = new CardInstance("enemy_soldier_001", "soldier", 1)
            {
                ControllerPlayerId = 0,
                IsFaceUp = true
            };

            playerZeroTableau.AddCard(soldierOne);
            playerZeroTableau.AddCard(soldierTwo);
            playerZeroTableau.AddCard(captain);
            playerZeroTableau.AddCard(enemyControlledSoldier);

            CardGameEngine engine = new CardGameEngine(state);

            return new TestBoard
            {
                State = state,
                Engine = engine,
                SoldierOne = soldierOne,
                SoldierTwo = soldierTwo,
                Captain = captain,
                EnemyControlledSoldier = enemyControlledSoldier
            };
        }

        private class TestBoard
        {
            public GameState State;
            public CardGameEngine Engine;
            public CardInstance SoldierOne;
            public CardInstance SoldierTwo;
            public CardInstance Captain;
            public CardInstance EnemyControlledSoldier;

            public CardExecutionContext CreateContext()
            {
                return new CardExecutionContext(
                    State,
                    Engine,
                    Captain,
                    0,
                    "unit_test");
            }
        }

        private class StoreValueStep : CardFunctionStep
        {
            private readonly object value;

            public StoreValueStep(object value, string storeResultAs)
            {
                StepName = "Store Value";
                this.value = value;
                StoreResultAs = storeResultAs;
            }

            public override void Execute(CardExecutionContext context)
            {
                context.SetResult(value, StoreResultAs);
            }
        }
    }
}