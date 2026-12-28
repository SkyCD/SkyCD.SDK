using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace SkyCD.SDK.Database.PluginData;

/// <summary>Defines an ordered value index on stored scalar properties of a plugin snapshot record.</summary>
/// <param name="Name">A logical index name unique within its table.</param>
/// <param name="Properties">
/// One or more scalar property selectors in index order, for example <c>record =&gt; record.TitleKey</c>.
/// Use a stored normalized property when the lookup requires a specific text comparison.
/// Selectors can box a value type, but cannot call functions or compute a value.
/// </param>
public sealed record PluginValueIndex<TRecord>(string Name, IReadOnlyList<Expression<Func<TRecord, object?>>> Properties);
