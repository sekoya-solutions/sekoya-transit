#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using NUnit.Framework;
using SekoyaTransit.Core.Content;
using SekoyaTransit.Core.Simulation;
using SekoyaTransit.Core.Simulation.Commands;
using SekoyaTransit.Core.World;
using SekoyaTransit.Presentation.Map;
using SekoyaTransit.UI.Shell;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace SekoyaTransit.Presentation.Tests.Map
{
    /// <summary>
    /// The Vehicles panel selection is what the map tints (Issue #367). Without
    /// <see cref="VehicleMapSelection.Pass"/> the marker keeps its ordinary color.
    /// </summary>
    public sealed class VehicleMapSelectionTests
    {
        [Test]
        public void Pass_PanelSelection_TintsThatTruckOrLocomotiveAndClearsWithThePanel()
        {
            GeneratedWorld world = CreateWorld();
            var processor = new SimulationCommandProcessor<GeneratedWorld>(world);
            var catalog = new ContentCatalog(
                Array.Empty<CargoDefinition>(),
                Array.Empty<IndustryDefinition>(),
                vehicles: ContentCatalog.CreatePlaceholderVehicles());
            int roadA = BuildStation(processor, world, world.TownAnchors[0], rail: false);
            int roadB = BuildStation(processor, world, world.TownAnchors[1], rail: false);
            int railA = BuildStation(processor, world, world.TownAnchors[0], rail: true);
            int railB = BuildStation(processor, world, world.TownAnchors[1], rail: true);
            Buy(processor, world, catalog, RouteMode.Road, catalog.StartingRoadVehicle.Id, roadA, roadB);
            Buy(processor, world, catalog, RouteMode.Rail, catalog.StartingRailLocomotive.Id, railA, railB);

            RoadVehicle truck = world.RoadVehicles[0];
            RailVehicle train = world.RailVehicles[0];
            Assert.That(truck.Id, Is.EqualTo(train.Id), "Road and rail ids are per mode and both start at the same number.");

            var items = new List<VehicleListItem>
            {
                new VehicleListItem(
                    VehicleListKind.Road,
                    truck.Id,
                    VehicleListStatusKind.Moving,
                    0,
                    20,
                    0L,
                    routeName: "Road",
                    routeId: truck.RouteId),
                new VehicleListItem(
                    VehicleListKind.Rail,
                    train.Id,
                    VehicleListStatusKind.Moving,
                    0,
                    20,
                    0L,
                    wagonCount: train.WagonCount,
                    maxWagons: 3,
                    routeName: "Rail",
                    routeId: train.RouteId),
            };
            using PanelHost panel = OpenPanel(items);
            var parent = new GameObject("VehicleMapSelectionTests");
            try
            {
                using var view = new MapVehicleView(world, parent.transform);
                VehicleMapSelection.Pass(view, () => panel.Controller.SelectedId, () => panel.Controller.SelectedKind);

                ClickTitle(panel.Controller, 0);
                view.Sync();

                SpriteRenderer roadMarker = RequireMarker(parent, "RoadVehicle_" + truck.Id);
                SpriteRenderer locoMarker = RequireMarker(parent, "RailVehicle_" + train.Id);
                SpriteRenderer wagonMarker = RequireMarker(parent, "RailWagon_" + train.Id + "_0");
                Assert.That(roadMarker.enabled, Is.True);
                Assert.That((Color32)roadMarker.color, Is.EqualTo(MapPlaceholderPalette.RoadVehicleSelected));
                Assert.That((Color32)locoMarker.color, Is.EqualTo(MapPlaceholderPalette.RailVehicle));
                Assert.That((Color32)wagonMarker.color, Is.EqualTo(MapPlaceholderPalette.RailWagon));

                ClickTitle(panel.Controller, 1);
                view.Sync();

                Assert.That((Color32)roadMarker.color, Is.EqualTo(MapPlaceholderPalette.RoadVehicle));
                Assert.That((Color32)locoMarker.color, Is.EqualTo(MapPlaceholderPalette.RailVehicleSelected));
                Assert.That((Color32)wagonMarker.color, Is.EqualTo(MapPlaceholderPalette.RailWagon));

                panel.Controller.SetOpen(false);
                view.Sync();

                Assert.That((Color32)roadMarker.color, Is.EqualTo(MapPlaceholderPalette.RoadVehicle));
                Assert.That((Color32)locoMarker.color, Is.EqualTo(MapPlaceholderPalette.RailVehicle));
                Assert.That((Color32)wagonMarker.color, Is.EqualTo(MapPlaceholderPalette.RailWagon));
            }
            finally
            {
                Object.DestroyImmediate(parent);
            }
        }

        [Test]
        public void Pass_UnassignedSelection_DrawsNoTint()
        {
            GeneratedWorld world = CreateWorld();
            var processor = new SimulationCommandProcessor<GeneratedWorld>(world);
            var catalog = new ContentCatalog(
                Array.Empty<CargoDefinition>(),
                Array.Empty<IndustryDefinition>(),
                vehicles: ContentCatalog.CreatePlaceholderVehicles());
            int roadA = BuildStation(processor, world, world.TownAnchors[0], rail: false);
            int roadB = BuildStation(processor, world, world.TownAnchors[1], rail: false);
            Buy(processor, world, catalog, RouteMode.Road, catalog.StartingRoadVehicle.Id, roadA, roadB);
            RoadVehicle truck = world.RoadVehicles[0];
            int routeId = truck.RouteId;
            int truckId = truck.Id;
            Accept(processor, new UnassignVehicleCommand(routeId, truckId));
            Assert.That(world.RoadVehicles.Count, Is.EqualTo(0));
            Assert.That(world.TryGetUnassignedRoadVehicle(truckId, out _), Is.True);

            var items = new List<VehicleListItem>
            {
                new VehicleListItem(VehicleListKind.Road, truckId, VehicleListStatusKind.Unassigned, 0, 20, 0L),
            };
            using PanelHost panel = OpenPanel(items);
            var parent = new GameObject("VehicleMapSelectionUnassignedTests");
            try
            {
                using var view = new MapVehicleView(world, parent.transform);
                VehicleMapSelection.Pass(view, () => panel.Controller.SelectedId, () => panel.Controller.SelectedKind);
                ClickTitle(panel.Controller, 0);
                Assert.That(panel.Controller.SelectedKind, Is.EqualTo(VehicleListKind.Road));
                Assert.That(panel.Controller.SelectedId, Is.EqualTo(truckId));

                view.Sync();

                SpriteRenderer[] renderers = parent.GetComponentsInChildren<SpriteRenderer>(true);
                for (int index = 0; index < renderers.Length; index++)
                {
                    Assert.That(renderers[index].enabled, Is.False);
                    Assert.That((Color32)renderers[index].color, Is.Not.EqualTo(MapPlaceholderPalette.RoadVehicleSelected));
                }
            }
            finally
            {
                Object.DestroyImmediate(parent);
            }
        }

        private static PanelHost OpenPanel(IReadOnlyList<VehicleListItem> items)
        {
            var settings = ScriptableObject.CreateInstance<PanelSettings>();
            var documentObject = new GameObject("VehicleMapSelectionPanel");
            var document = documentObject.AddComponent<UIDocument>();
            document.panelSettings = settings;
            VisualElement root = document.rootVisualElement;
            var panel = new VisualElement();
            var title = new Label();
            var hint = new Label();
            var list = new ScrollView();
            var empty = new Label();
            panel.Add(title);
            panel.Add(hint);
            panel.Add(list);
            panel.Add(empty);
            root.Add(panel);
            var controller = new VehiclesPanelController(
                panel,
                title,
                hint,
                list,
                empty,
                () => items,
                () => new VehiclesPanelState(false, 100000L, 4000L),
                new VehiclesPanelActions((_, _) => { }, _ => { }, _ => { }, _ => { }),
                null,
                new ShellTextCache(),
                () => CultureInfo.InvariantCulture);
            controller.SetOpen(true);
            return new PanelHost(controller, documentObject, settings);
        }

        private sealed class PanelHost : IDisposable
        {
            private readonly GameObject _document;
            private readonly PanelSettings _settings;

            public PanelHost(VehiclesPanelController controller, GameObject document, PanelSettings settings)
            {
                Controller = controller;
                _document = document;
                _settings = settings;
            }

            public VehiclesPanelController Controller { get; }

            public void Dispose()
            {
                Controller.Dispose();
                Object.DestroyImmediate(_document);
                Object.DestroyImmediate(_settings);
            }
        }

        private static void ClickTitle(VehiclesPanelController panel, int rowIndex)
        {
            var rows = new List<VisualElement>();
            panel.Panel.Query(className: "vehicles-row").ToList(rows);
            Label title = rows[rowIndex].Q<Label>(className: "vehicles-row-title");
            using (ClickEvent click = ClickEvent.GetPooled())
            {
                click.target = title;
                title.SendEvent(click);
            }
        }

        private static GeneratedWorld CreateWorld()
        {
            var settings = new WorldGenerationSettings(
                new TownPlacementSettings(MapSize.Small, 2, 16),
                5,
                new[]
                {
                    new IndustryPlacementRule("forest", 1, Array.Empty<string>(), new[] { "wood" }, 1, 0),
                });
            return WorldGenerator.Generate(settings, 36701UL);
        }

        private static int BuildStation(
            SimulationCommandProcessor<GeneratedWorld> processor,
            GeneratedWorld world,
            TileCoordinate anchor,
            bool rail)
        {
            TileCoordinate tile = FindFreeAdjacentTile(world, anchor);
            if (rail)
            {
                Accept(processor, new BuildRailStationCommand(tile));
                Assert.That(world.TryGetRailStationAt(tile, out RailStation? station), Is.True);
                return station!.Id;
            }

            Accept(processor, new BuildRoadStationCommand(tile));
            Assert.That(world.TryGetRoadStationAt(tile, out RoadStation? roadStation), Is.True);
            return roadStation!.Id;
        }

        private static void Buy(
            SimulationCommandProcessor<GeneratedWorld> processor,
            GeneratedWorld world,
            ContentCatalog catalog,
            RouteMode mode,
            string typeId,
            int stationA,
            int stationB)
        {
            int routeId = world.NextRouteId;
            Accept(processor, new CreateRouteCommand(mode + " " + routeId));
            Accept(processor, new AddRouteStopCommand(routeId, mode, stationA));
            Accept(processor, new AddRouteStopCommand(routeId, mode, stationB));
            Accept(
                processor,
                new BuyVehicleForRouteCommand(routeId, catalog, typeId, GameDate.FirstYear));
        }

        private static void Accept(
            SimulationCommandProcessor<GeneratedWorld> processor,
            ISimulationCommand<GeneratedWorld> command)
        {
            CommandProcessingResult result = processor.Process(Tick.Zero, command);
            Assert.That(result.IsAccepted, Is.True, result.RejectionReason);
        }

        private static TileCoordinate FindFreeAdjacentTile(GeneratedWorld world, TileCoordinate anchor)
        {
            int size = SiteFootprint.TownSize;
            for (int dy = -1; dy <= size; dy++)
            {
                for (int dx = -1; dx <= size; dx++)
                {
                    var candidate = new TileCoordinate(anchor.X + dx, anchor.Y + dy);
                    if (!world.Map.Contains(candidate) || SiteFootprint.Contains(anchor, candidate, size))
                    {
                        continue;
                    }

                    if (!IsOrthogonallyTouchingBlock(world, anchor, candidate, size) || !IsFree(world, candidate))
                    {
                        continue;
                    }

                    return candidate;
                }
            }

            throw new InvalidOperationException("No free tile next to the town.");
        }

        private static bool IsOrthogonallyTouchingBlock(
            GeneratedWorld world,
            TileCoordinate anchor,
            TileCoordinate candidate,
            int size)
        {
            TileCoordinate[] neighbors =
            {
                new TileCoordinate(candidate.X - 1, candidate.Y),
                new TileCoordinate(candidate.X + 1, candidate.Y),
                new TileCoordinate(candidate.X, candidate.Y - 1),
                new TileCoordinate(candidate.X, candidate.Y + 1),
            };
            for (int index = 0; index < neighbors.Length; index++)
            {
                TileCoordinate neighbor = neighbors[index];
                if (world.Map.Contains(neighbor) && SiteFootprint.Contains(anchor, neighbor, size))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsFree(GeneratedWorld world, TileCoordinate tile)
        {
            TileMap map = world.Map;
            return map.GetObjectId(tile) == TileMap.NoObjectId
                && map.GetRoadTypeId(tile) == TileMap.NoRoadTypeId
                && map.GetRailTypeId(tile) == TileMap.NoRailTypeId
                && map.GetStationId(tile) == TileMap.NoStationId
                && map.GetRailStationId(tile) == TileMap.NoRailStationId;
        }

        private static SpriteRenderer RequireMarker(GameObject parent, string name)
        {
            SpriteRenderer[] renderers = parent.GetComponentsInChildren<SpriteRenderer>(true);
            for (int index = 0; index < renderers.Length; index++)
            {
                if (renderers[index].gameObject.name == name)
                {
                    return renderers[index];
                }
            }

            Assert.Fail("Missing marker " + name);
            return null!;
        }
    }
}
