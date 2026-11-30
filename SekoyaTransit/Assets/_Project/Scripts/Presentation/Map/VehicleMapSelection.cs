#nullable enable
using System;
using SekoyaTransit.UI.Shell;

namespace SekoyaTransit.Presentation.Map
{
    /// <summary>
    /// Connects the Vehicles panel selection to the map tint (Issue #367).
    /// </summary>
    public static class VehicleMapSelection
    {
        /// <summary>
        /// Passes the panel's current selection into <paramref name="view"/>. The providers are read on every sync,
        /// so closing the panel or selling the vehicle clears the tint as soon as they return null.
        /// </summary>
        public static void Pass(
            MapVehicleView view,
            Func<int?>? selectedVehicleId,
            Func<VehicleListKind?>? selectedVehicleKind)
        {
#pragma warning disable CA1510
            if (view is null)
            {
                throw new ArgumentNullException(nameof(view));
            }
#pragma warning restore CA1510

            view.SetSelectedVehicleProviders(selectedVehicleId, selectedVehicleKind);
        }
    }
}
