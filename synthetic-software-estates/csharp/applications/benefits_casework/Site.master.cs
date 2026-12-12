using System;
using System.Web.UI;

namespace Meridian.Benefits
{
    public partial class SiteMaster : MasterPage
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            EnvironmentLabel.Text = "Employee benefits - Open enrollment";
        }
    }
}
