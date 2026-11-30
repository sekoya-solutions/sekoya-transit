#nullable enable

namespace SekoyaTransit.Core.Save
{
    /// <summary>
    /// Factory for the production save migration pipeline at <see cref="SaveSnapshot.CurrentFormatVersion"/>.
    /// </summary>
    public static class CurrentSaveMigrations
    {
        /// <summary>
        /// Creates the migration pipeline that loads format 27 and newer up to the current version.
        /// Older saves are refused. The migrations that stepped through formats 1 to 26 were removed
        /// in Issue #366; nothing could reach them once 27 became the oldest loadable format.
        /// </summary>
        public static SaveMigrationPipeline CreatePipeline()
        {
            return new SaveMigrationPipeline(
                SaveSnapshot.CurrentFormatVersion,
                new ISaveMigration[]
                {
                    new SaveFormatV27ToV28TownLastMonthMigration(),
                    new SaveFormatV28ToV29VehicleLastMonthIncomeMigration(),
                    new SaveFormatV29ToV30IndustryLastMonthMigration(),
                    new SaveFormatV30ToV31FullMonthFiguresMigration(),
                    new SaveFormatV31ToV32FinanceMonthsByModeMigration(),
                    new SaveFormatV32ToV33CheatsMigration(),
                    new SaveFormatV33ToV34LastMonthAfterFirstCloseMigration()
                },
                SaveSnapshot.MinimumLoadableFormatVersion);
        }
    }
}
