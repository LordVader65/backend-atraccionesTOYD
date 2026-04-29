using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Common;

public class PagedResult<T>
{
    public IReadOnlyCollection<T> items { get; set; } = Array.Empty<T>();
    public int page_number { get; set; }
    public int page_size { get; set; }
    public long total_records { get; set; }
    public long total_pages => page_size <= 0 ? 0 : (long)Math.Ceiling((double)total_records / page_size);
}