using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Kampus
{
    public class ProblemsPage : CrudPage<Problem>
    {
        public ProblemsPage() : base(DataStore.Problems)
        {
        }

        // Add and edit use the designed ProblemForm window
        protected override Form CreateDesignedDialog(Problem item)
        {
            return new ProblemForm(item);
        }

        protected override string Heading { get { return "Problems & solutions"; } }
        protected override string Subheading { get { return "Common problems with ready-made solutions."; } }
        protected override string ItemName { get { return "problem"; } }
        protected override string AddText { get { return "+ Add problem"; } }

        protected override FieldSpec[] Fields
        {
            get
            {
                return new[]
                {
                    new FieldSpec("Title", "Problem", FieldKind.Text, true),
                    new FieldSpec("Category", "Category", FieldKind.Choice, true, KbuData.ProblemCategories),
                    new FieldSpec("Solution", "Solution", FieldKind.Multiline, true)
                };
            }
        }

        protected override Dictionary<string, string> ToValues(Problem item)
        {
            return new Dictionary<string, string>
            {
                { "Title", item.Title },
                { "Category", item.Category },
                { "Solution", item.Solution }
            };
        }

        protected override Problem FromValues(Dictionary<string, string> v, Problem existing)
        {
            Problem problem = existing ?? new Problem();
            problem.Title = v["Title"];
            problem.Category = v["Category"];
            problem.Solution = v["Solution"];
            return problem;
        }

        protected override string CardTitle(Problem item) { return item.Title; }
        protected override string CardMeta(Problem item) { return item.Category; }
        protected override string CardBody(Problem item) { return item.Solution; }

        protected override IEnumerable<Problem> Sort(IEnumerable<Problem> items)
        {
            return items.OrderBy(p => p.Category).ThenBy(p => p.Title);
        }
    }
}
