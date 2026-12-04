using Microsoft.SqlServer.TransactSql.ScriptDom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Security
{
    public class ReadOnlySqlValidator
    {
        private static readonly HashSet<string> AllowedTables =["Orders","OrderItems","Products"];

        public static void Validate(string sql)
        {
            if (string.IsNullOrWhiteSpace(sql))
                throw new ArgumentException("SQL query is required.");

            var parser = new TSql160Parser(initialQuotedIdentifiers: true);

            using var reader = new StringReader(sql);

            var fragment = parser.Parse(reader, out var errors);

            if (errors.Count > 0)
                throw new ArgumentException("Invalid SQL syntax.");

            if (fragment is not TSqlScript script ||
                script.Batches.Count != 1 ||
                script.Batches[0].Statements.Count != 1 ||
                script.Batches[0].Statements[0] is not SelectStatement)
            {
                throw new ArgumentException("Only a single SELECT statement is allowed.");
            }

            var visitor = new ReadOnlySqlVisitor();

            fragment.Accept(visitor);

            if (!visitor.IsValid)
                throw new ArgumentException("Query contains an unauthorized table or operation.");
        }

        private sealed class ReadOnlySqlVisitor : TSqlFragmentVisitor
        {
            //use ai agent to read sql
            public bool IsValid { get; private set; } = true;

            public override void ExplicitVisit(NamedTableReference node)
            {
                var identifiers = node.SchemaObject.Identifiers;

                var tableName = node.SchemaObject.BaseIdentifier.Value;

                var schemaName = identifiers.Count > 1
                    ? identifiers[^2].Value
                    : "dbo";

                // Reject cross-database and multi-part table references.
                if (identifiers.Count > 2 ||
                    !string.Equals(
                        schemaName,
                        "dbo",
                        StringComparison.OrdinalIgnoreCase) ||
                    !AllowedTables.Contains(tableName))
                {
                    IsValid = false;
                }

                base.ExplicitVisit(node);
            }

            public override void ExplicitVisit(
                QuerySpecification node)
            {
                // SELECT INTO is not allowed.
                if (node.Into is not null)
                    IsValid = false;

                base.ExplicitVisit(node);
            }
        }
    }
}
