using NUnit.Framework;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Maths;
using Robust.UnitTesting.Server;

namespace Robust.UnitTesting.Shared.Map;

[TestFixture]
public sealed class MapInitTraversalTest
{
    [Test]
    public void InitializesChildOfAlreadyInitializedGrid()
    {
        var sim = RobustServerSimulation.NewSimulation().InitializeInstance();
        var entities = sim.Resolve<IEntityManager>();
        var maps = entities.System<SharedMapSystem>();
        maps.CreateMap(out var mapId, runMapInit: false);
        var grid = maps.CreateGridEntity(mapId);
        maps.SetTile(grid, Vector2i.Zero, new Tile(1));
        entities.RunMapInit(grid.Owner, entities.GetComponent<MetaDataComponent>(grid.Owner));

        var child = entities.SpawnEntity(null, new EntityCoordinates(grid.Owner, 0, 0));
        Assert.That(entities.GetComponent<TransformComponent>(child).ParentUid, Is.EqualTo(grid.Owner));
        var metadata = entities.GetComponent<MetaDataComponent>(child);
        Assert.That(metadata.EntityLifeStage, Is.EqualTo(EntityLifeStage.Initialized));

        maps.InitializeMap(mapId);
        Assert.That(metadata.EntityLifeStage, Is.EqualTo(EntityLifeStage.MapInitialized));
        maps.DeleteMap(mapId);
    }
}
