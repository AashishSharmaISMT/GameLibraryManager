using System;
using System.Collections.Generic;
using System.Text;
using GameLibraryManager.Models;
using GameLibraryManager.Repositories;
using Xunit;

namespace GameLibraryManager.Tests
{
    public class JsonPlayerRepositoryTests
    {
        private static string TempFile() =>
            Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.json");

        [Fact]
        public void SaveThenLoad_KeepsStats()
        {
            string path = TempFile();
            var first = new JsonPlayerRepository(path);
            var player = new Player { Id = 1, Username = "Asha" };
            player.GetOrAddStats(1).RecordPlayTime(2.5);
            first.Add(player);
            first.Save();

            var second = new JsonPlayerRepository(path);
            second.Load();

            Assert.Equal(2.5, second.FindById(1)!.GetStats(1)!.HoursPlayed);
            File.Delete(path);
        }

        [Fact]
        public void BadJson_ThrowsInvalidData()
        {
            string path = TempFile();
            File.WriteAllText(path, "{ not json");
            Assert.Throws<InvalidDataException>(() => new JsonPlayerRepository(path).Load());
            File.Delete(path);
        }
    }
}
