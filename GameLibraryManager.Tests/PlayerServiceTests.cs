using System;
using System.Collections.Generic;
using System.Text;
using GameLibraryManager.Logging;
using GameLibraryManager.Repositories;
using GameLibraryManager.Services;
using Xunit;

namespace GameLibraryManager.Tests
{

    public class PlayerServiceTests
    {
        [Fact]
        public void AddedPlayer_CanBeFoundByIdAndName()
        {
            string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            var service = new PlayerService(
                new JsonPlayerRepository(path + ".json"), new FileAppLogger(path + ".txt"), []);

            var added = service.AddPlayer("Asha");

            Assert.Same(added, service.FindById(added.Id));
            Assert.Same(added, service.FindByUsername("asha"));
            File.Delete(path + ".json");
            File.Delete(path + ".txt");
        }
    }
}
