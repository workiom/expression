using Albatross.Expression.Documentation;
using Albatross.Expression.Documentation.Attributes;
using Albatross.Expression.Tokens;
using System;
using System.Linq;

namespace Albatross.Expression.Operations
{
    [FunctionDoc(Group.Text, "{token}( )",
@"### Converts the text to lowercase letters.
#### Inputs:
- text: String
#### Outputs:
- String"
    )]
    [ParserOperation]
    public class Lower : PrefixOperationToken
    {

        public override string Name { get { return "Lower"; } }
        public override int MinOperandCount { get { return 1; } }
        public override int MaxOperandCount { get { return 1; } }
        public override bool Symbolic { get { return false; } }

        public override object EvalValue(Func<string, object> context)
        {
            object value = Operands.First().EvalValue(context);
            if (value == null) { return null; }

            // Invariant, so the result doesn't depend on the language of the user who saves the record
            return Convert.ToString(value).ToLowerInvariant();
        }
    }
}
