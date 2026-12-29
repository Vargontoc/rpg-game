using System;
using GameCore.Components;
using Xunit;

namespace GameCore.Tests.Components
{
    public class TamingComponentTests
    {
        [Fact]
        public void IncreaseTrust_ValidAmount_StoresTrustForTamer()
        {
            var taming = new TamingComponent();
            var tamerA = Guid.NewGuid();

            taming.IncreaseTrust(tamerA, 20f);

            Assert.Equal(20f, taming.GetTrust(tamerA));
        }

        [Fact]
        public void IncreaseTrust_MultipleTamers_TracksTrustIndependently()
        {
            var taming = new TamingComponent();
            var tamerA = Guid.NewGuid();
            var tamerB = Guid.NewGuid();

            taming.IncreaseTrust(tamerA, 20f);
            taming.IncreaseTrust(tamerB, 40f);

            Assert.Equal(20f, taming.GetTrust(tamerA));
            Assert.Equal(40f, taming.GetTrust(tamerB));
        }

        [Fact]
        public void IncreaseTrust_ExceedsMaximum_ClampsTrustToHundred()
        {
            var taming = new TamingComponent();
            var tamerA = Guid.NewGuid();

            taming.IncreaseTrust(tamerA, 20f);
            taming.IncreaseTrust(tamerA, 150f);

            Assert.Equal(100f, taming.GetTrust(tamerA));
        }

        [Fact]
        public void TryTame_TamerBelowMaximumTrust_ReturnsFalse()
        {
            var taming = new TamingComponent();
            var tamerA = Guid.NewGuid();
            var tamerB = Guid.NewGuid();

            taming.IncreaseTrust(tamerA, 100f);
            taming.IncreaseTrust(tamerB, 40f);

            Assert.False(taming.TryTame(tamerB));
            Assert.False(taming.IsTamed);
            Assert.Null(taming.TamerId);
        }

        [Fact]
        public void TryTame_TamerAtMaximumTrust_ReturnsTrueAndStoresTamerId()
        {
            var taming = new TamingComponent();
            var tamerA = Guid.NewGuid();

            taming.IncreaseTrust(tamerA, 100f);

            Assert.True(taming.TryTame(tamerA));
            Assert.True(taming.IsTamed);
            Assert.Equal(tamerA, taming.TamerId);
        }

        [Fact]
        public void TryTame_WhenAlreadyTamedByAnotherTamer_ReturnsFalse()
        {
            var taming = new TamingComponent();
            var tamerA = Guid.NewGuid();
            var tamerB = Guid.NewGuid();

            taming.IncreaseTrust(tamerA, 100f);
            taming.IncreaseTrust(tamerB, 100f);

            Assert.True(taming.TryTame(tamerA));
            Assert.False(taming.TryTame(tamerB));
            Assert.Equal(tamerA, taming.TamerId);
        }

        [Fact]
        public void TamingOperations_SequentialFlow_MatchesExpectedResults()
        {
            var taming = new TamingComponent();
            var tamerA = Guid.NewGuid();
            var tamerB = Guid.NewGuid();

            taming.IncreaseTrust(tamerA, 20f);
            Assert.Equal(20f, taming.GetTrust(tamerA));

            taming.IncreaseTrust(tamerB, 40f);
            Assert.Equal(40f, taming.GetTrust(tamerB));
            Assert.Equal(20f, taming.GetTrust(tamerA));

            taming.IncreaseTrust(tamerA, 150f);
            Assert.Equal(100f, taming.GetTrust(tamerA));

            Assert.False(taming.TryTame(tamerB));
            Assert.True(taming.TryTame(tamerA));
            Assert.False(taming.TryTame(tamerB));
            Assert.Equal(tamerA, taming.TamerId);
        }
    }
}
