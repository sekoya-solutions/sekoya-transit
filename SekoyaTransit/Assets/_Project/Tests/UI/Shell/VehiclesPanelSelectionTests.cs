#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using NUnit.Framework;
using SekoyaTransit.UI.Shell;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace SekoyaTransit.UI.Tests.Shell
{
    /// <summary>
    /// Card selection in the Vehicles panel (Issue #367): one vehicle, cleared on close and on sale, and the sell
    /// button, wagon buttons and route link do not select.
    /// </summary>
    public sealed class VehiclesPanelSelectionTests
    {
        private readonly List<VehicleListItem> _items = new List<VehicleListItem>();
        private readonly List<(VehicleListKind Kind, int Id)> _sold = new List<(VehicleListKind, int)>();
        private readonly List<int> _openedRoutes = new List<int>();
        private readonly List<int> _wagonAdds = new List<int>();
        private readonly List<int> _wagonSales = new List<int>();
        private GameObject? _documentObject;
        private PanelSettings? _panelSettings;
        private VehiclesPanelController? _panel;

        [SetUp]
        public void SetUp()
        {
            _items.Clear();
            _items.Add(Road(7, "North", 3));
            _items.Add(Road(8, "South", 4));
            _items.Add(new VehicleListItem(
                VehicleListKind.Rail,
                7,
                VehicleListStatusKind.Moving,
                0,
                20,
                0L,
                wagonCount: 1,
                maxWagons: 3,
                routeName: "Iron",
                routeId: 5));
            _items.Add(new VehicleListItem(
                VehicleListKind.Road,
                9,
                VehicleListStatusKind.Unassigned,
                0,
                20,
                0L));
            _sold.Clear();
            _openedRoutes.Clear();
            _wagonAdds.Clear();
            _wagonSales.Clear();

            _panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
            _documentObject = new GameObject("VehiclesPanelSelectionTests");
            var document = _documentObject.AddComponent<UIDocument>();
            document.panelSettings = _panelSettings;
            VisualElement root = document.rootVisualElement;
            Assert.That(root.panel, Is.Not.Null);

            var panel = new VisualElement { name = "vehicles-panel" };
            var title = new Label { name = "vehicles-title" };
            var hint = new Label { name = "vehicles-station-hint" };
            var list = new ScrollView { name = "vehicles-list" };
            var empty = new Label { name = "vehicles-empty" };
            panel.Add(title);
            panel.Add(hint);
            panel.Add(list);
            panel.Add(empty);
            root.Add(panel);

            _panel = new VehiclesPanelController(
                panel,
                title,
                hint,
                list,
                empty,
                () => _items,
                () => new VehiclesPanelState(false, 100000L, 4000L, 2000L),
                new VehiclesPanelActions(
                    (kind, id) =>
                    {
                        _sold.Add((kind, id));
                        _items.RemoveAll(item => item.Kind == kind && item.Id == id);
                    },
                    id => _wagonAdds.Add(id),
                    id => _wagonSales.Add(id),
                    routeId => _openedRoutes.Add(routeId)),
                null,
                new ShellTextCache(),
                () => CultureInfo.InvariantCulture);
            _panel.SetOpen(true);
        }

        [TearDown]
        public void TearDown()
        {
            _panel?.Dispose();
            Object.DestroyImmediate(_documentObject);
            Object.DestroyImmediate(_panelSettings);
        }

        [Test]
        public void CardClick_SelectsThatVehicleAndMovesWhenAnotherCardIsClicked()
        {
            Click(TitleOf(0));

            Assert.That(_panel!.SelectedKind, Is.EqualTo(VehicleListKind.Road));
            Assert.That(_panel.SelectedId, Is.EqualTo(7));
            Assert.That(Row(0).ClassListContains("vehicles-row--selected"), Is.True);
            Assert.That(Row(1).ClassListContains("vehicles-row--selected"), Is.False);

            Click(TitleOf(0));

            Assert.That(_panel.SelectedId, Is.EqualTo(7));
            Assert.That(Row(0).ClassListContains("vehicles-row--selected"), Is.True);

            Click(TitleOf(1));

            Assert.That(_panel.SelectedKind, Is.EqualTo(VehicleListKind.Road));
            Assert.That(_panel.SelectedId, Is.EqualTo(8));
            Assert.That(Row(0).ClassListContains("vehicles-row--selected"), Is.False);
            Assert.That(Row(1).ClassListContains("vehicles-row--selected"), Is.True);
            Assert.That(SelectedRowCount(), Is.EqualTo(1));
            Assert.That(_sold, Is.Empty);
            Assert.That(_openedRoutes, Is.Empty);
        }

        [Test]
        public void CardClick_SameIdOnTheOtherMode_SelectsOnlyThatKind()
        {
            Click(TitleOf(0));
            Click(TitleOf(2));

            Assert.That(_panel!.SelectedKind, Is.EqualTo(VehicleListKind.Rail));
            Assert.That(_panel.SelectedId, Is.EqualTo(7));
            Assert.That(Row(0).ClassListContains("vehicles-row--selected"), Is.False);
            Assert.That(Row(2).ClassListContains("vehicles-row--selected"), Is.True);
        }

        [Test]
        public void CardClick_UnassignedVehicle_CanBeSelected()
        {
            Click(TitleOf(3));

            Assert.That(_panel!.SelectedKind, Is.EqualTo(VehicleListKind.Road));
            Assert.That(_panel.SelectedId, Is.EqualTo(9));
            Assert.That(Row(3).ClassListContains("vehicles-row--selected"), Is.True);
        }

        [Test]
        public void RouteLinkClick_OpensTheRouteAndDoesNotSelect()
        {
            Click(TitleOf(1));

            Click(Row(0).Q<Label>(className: "vehicles-route-link"));

            Assert.That(_openedRoutes, Is.EqualTo(new[] { 3 }));
            Assert.That(_panel!.SelectedKind, Is.EqualTo(VehicleListKind.Road));
            Assert.That(_panel.SelectedId, Is.EqualTo(8));
            Assert.That(Row(0).ClassListContains("vehicles-row--selected"), Is.False);
        }

        [Test]
        public void SellAndWagonClicks_DoNotSelect_AndSellingTheSelectedVehicleClearsIt()
        {
            Click(TitleOf(0));

            Press(ButtonsOf(1)[0]);

            Assert.That(_sold, Is.EqualTo(new[] { (VehicleListKind.Road, 8) }));
            Assert.That(_panel!.SelectedKind, Is.EqualTo(VehicleListKind.Road));
            Assert.That(_panel.SelectedId, Is.EqualTo(7));

            // Selling road 8 drops that card, so the train is now the second row.
            Click(TitleOf(1));
            Press(ButtonsOf(1)[0]);
            Press(ButtonsOf(1)[1]);

            Assert.That(_wagonAdds, Is.EqualTo(new[] { 7 }));
            Assert.That(_wagonSales, Is.EqualTo(new[] { 7 }));
            Assert.That(_panel.SelectedKind, Is.EqualTo(VehicleListKind.Rail));
            Assert.That(_panel.SelectedId, Is.EqualTo(7));

            Press(ButtonsOf(1)[2]);

            Assert.That(_sold, Is.EqualTo(new[] { (VehicleListKind.Road, 8), (VehicleListKind.Rail, 7) }));
            Assert.That(_panel.SelectedKind, Is.Null);
            Assert.That(_panel.SelectedId, Is.Null);
            Assert.That(SelectedRowCount(), Is.EqualTo(0));
        }

        [Test]
        public void Close_ClearsTheSelection()
        {
            Click(TitleOf(0));

            _panel!.SetOpen(false);

            Assert.That(_panel.SelectedKind, Is.Null);
            Assert.That(_panel.SelectedId, Is.Null);
            Assert.That(Row(0).ClassListContains("vehicles-row--selected"), Is.False);

            _panel.SetOpen(true);

            Assert.That(_panel.SelectedId, Is.Null);
            Assert.That(SelectedRowCount(), Is.EqualTo(0));
        }

        private static VehicleListItem Road(int id, string routeName, int routeId)
        {
            return new VehicleListItem(
                VehicleListKind.Road,
                id,
                VehicleListStatusKind.Moving,
                0,
                20,
                0L,
                routeName: routeName,
                routeId: routeId);
        }

        private VisualElement Row(int index)
        {
            var rows = new List<VisualElement>();
            _panel!.Panel.Query(className: "vehicles-row").ToList(rows);
            return rows[index];
        }

        private Label TitleOf(int index)
        {
            return Row(index).Q<Label>(className: "vehicles-row-title");
        }

        private Button[] ButtonsOf(int index)
        {
            var buttons = new List<Button>();
            Row(index).Query<Button>().ToList(buttons);
            return buttons.ToArray();
        }

        private int SelectedRowCount()
        {
            var rows = new List<VisualElement>();
            _panel!.Panel.Query(className: "vehicles-row--selected").ToList(rows);
            return rows.Count;
        }

        private static void Click(VisualElement element)
        {
            using (ClickEvent click = ClickEvent.GetPooled())
            {
                click.target = element;
                element.SendEvent(click);
            }
        }

        // A synthetic ClickEvent does not activate UI Toolkit's button manipulator, so the production clicked handler
        // is invoked the way a pointer click would, after the click has had its chance to bubble to the card.
        private static void Press(Button button)
        {
            Click(button);
            FieldInfo? field = typeof(Clickable).GetField(
                "clicked",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(field, Is.Not.Null);
            var handler = field!.GetValue(button.clickable) as Action;
            Assert.That(handler, Is.Not.Null);
            handler!.Invoke();
        }
    }
}
