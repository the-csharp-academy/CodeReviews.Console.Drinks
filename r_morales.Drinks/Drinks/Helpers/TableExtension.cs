using Spectre.Console;

namespace Drinks_Info.Helpers
{
    public static class TableExtension
    {
        public static Table ToSpectreTable<T>(this IEnumerable<T> items)
        {
            var table = new Table();
            var props = typeof(T).GetProperties();

            foreach (var prop in props)
                table.AddColumn(prop.Name);

            foreach (var item in items)
                table.AddRow(props.Select(p => Markup.Escape(p.GetValue(item)?.ToString() ?? "")).ToArray());

            return table;
        }
    }
}
