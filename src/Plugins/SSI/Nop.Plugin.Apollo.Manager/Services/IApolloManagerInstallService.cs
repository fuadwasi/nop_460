using System;
using System.Threading.Tasks;

namespace Nop.Plugin.Apollo.Manager.Services
{

    public partial interface IApolloManagerInstallService
    {

        #region Methods

        public Task InstallPermissionsAsync(bool install);

        public Task InstallLocalisationAsync(bool install);

        public Task InstallMessageTemaplatesAsync(bool install);

        public Task InstallCompanyAttributesAsync(bool install);

        #endregion

    }
}
