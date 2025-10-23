using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using Nop.Services.Logging;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Web.Areas.Admin.Infrastructure.Mapper.Extensions;
using Nop.Web.Framework.Mvc;
using Nop.Web.Framework.Mvc.Filters;
using Nop.Web.Areas.Admin.Controllers;

using Nop.Plugin.Apollo.Manager.Domain.Company;
using Nop.Plugin.Apollo.Manager.Factories;
using Nop.Plugin.Apollo.Manager.Models.Company;
using Nop.Plugin.Apollo.Manager.Services;
using DocumentFormat.OpenXml.EMMA;
using Nop.Plugin.Apollo.Manager.Models.Departments;

namespace Nop.Plugin.Apollo.Manager.Controllers
{
    public partial class CompanyAttributeController : BaseAdminController
    {
        #region Fields

        private readonly ICustomerActivityService _companyActivityService;
        private readonly ICompanyAttributeModelFactory _companyAttributeModelFactory;
        private readonly ICompanyAttributeService _companyAttributeService;
        private readonly ILocalizationService _localizationService;
        private readonly ILocalizedEntityService _localizedEntityService;
        private readonly INotificationService _notificationService;
        private readonly IPermissionService _permissionService;

        #endregion

        #region Ctor

        public CompanyAttributeController(ICustomerActivityService companyActivityService,
            ICompanyAttributeModelFactory companyAttributeModelFactory,
            ICompanyAttributeService companyAttributeService,
            ILocalizationService localizationService,
            ILocalizedEntityService localizedEntityService,
            INotificationService notificationService,
            IPermissionService permissionService)
        {
            _companyActivityService = companyActivityService;
            _companyAttributeModelFactory = companyAttributeModelFactory;
            _companyAttributeService = companyAttributeService;
            _localizationService = localizationService;
            _localizedEntityService = localizedEntityService;
            _notificationService = notificationService;
            _permissionService = permissionService;
        }

        #endregion

        #region Utilities

        protected virtual async Task UpdateAttributeLocalesAsync(CompanyAttribute companyAttribute, CompanyAttributeModel model)
        {
            foreach (var localized in model.Locales)
            {
                await _localizedEntityService.SaveLocalizedValueAsync(companyAttribute,
                    x => x.Name,
                    localized.Name,
                    localized.LanguageId);
            }
        }

        protected virtual async Task UpdateValueLocalesAsync(CompanyAttributeValue companyAttributeValue, CompanyAttributeValueModel model)
        {
            foreach (var localized in model.Locales)
            {
                await _localizedEntityService.SaveLocalizedValueAsync(companyAttributeValue,
                    x => x.Name,
                    localized.Name,
                    localized.LanguageId);
            }
        }

        #endregion

        #region Company attributes

        public virtual IActionResult Index()
        {
            return RedirectToAction("List");
        }

        public virtual async Task<IActionResult> List()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            //prepare model
            var model = await _companyAttributeModelFactory.PrepareCompanyAttributeSearchModelAsync(new CompanyAttributeSearchModel());

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/CompanyAttribute/List.cshtml", model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> List(CompanyAttributeSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _companyAttributeModelFactory.PrepareCompanyAttributeListModelAsync(searchModel);

            return Json(model);
        }

        public virtual async Task<IActionResult> Create()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            //prepare model
            var model = await _companyAttributeModelFactory.PrepareCompanyAttributeModelAsync(new CompanyAttributeModel(), null);

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/CompanyAttribute/Create.cshtml", model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> Create(CompanyAttributeModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            if (ModelState.IsValid)
            {
                var companyAttribute = model.ToEntity<CompanyAttribute>();
                await _companyAttributeService.InsertCompanyAttributeAsync(companyAttribute);

                //activity log
                await _companyActivityService.InsertActivityAsync("AddNewCompanyAttribute",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddNewCompanyAttribute"), companyAttribute.Id),
                    companyAttribute);

                //locales
                await UpdateAttributeLocalesAsync(companyAttribute, model);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.CompanyAttributes.Added"));

                if (!continueEditing)
                    return RedirectToAction("List");
                
                return RedirectToAction("Edit", new { id = companyAttribute.Id });
            }
            
            //prepare model
            model = await _companyAttributeModelFactory.PrepareCompanyAttributeModelAsync(model, null, true);

            //if we got this far, something failed, redisplay form
            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/CompanyAttribute/List.cshtml", model);
        }

        public virtual async Task<IActionResult> Edit(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            //try to get a company attribute with the specified id
            var companyAttribute = await _companyAttributeService.GetCompanyAttributeByIdAsync(id);
            if (companyAttribute == null)
                return RedirectToAction("List");

            //prepare model
            var model = await _companyAttributeModelFactory.PrepareCompanyAttributeModelAsync(null, companyAttribute);

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/CompanyAttribute/Edit.cshtml", model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> Edit(CompanyAttributeModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            var companyAttribute = await _companyAttributeService.GetCompanyAttributeByIdAsync(model.Id);
            if (companyAttribute == null)
                //no company attribute found with the specified id
                return RedirectToAction("List");

            if (!ModelState.IsValid)
                //if we got this far, something failed, redisplay form
                return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/CompanyAttribute/Edit.cshtml", model);

            companyAttribute = model.ToEntity(companyAttribute);
            await _companyAttributeService.UpdateCompanyAttributeAsync(companyAttribute);

            //activity log
            await _companyActivityService.InsertActivityAsync("EditCompanyAttribute",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.EditCompanyAttribute"), companyAttribute.Id),
                companyAttribute);

            //locales
            await UpdateAttributeLocalesAsync(companyAttribute, model);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.CompanyAttributes.Updated"));

            if (!continueEditing)
                return RedirectToAction("List");
            
            return RedirectToAction("Edit", new { id = companyAttribute.Id });
        }

        [HttpPost]
        public virtual async Task<IActionResult> Delete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            var companyAttribute = await _companyAttributeService.GetCompanyAttributeByIdAsync(id);
            await _companyAttributeService.DeleteCompanyAttributeAsync(companyAttribute);

            //activity log
            await _companyActivityService.InsertActivityAsync("DeleteCompanyAttribute",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteCompanyAttribute"), companyAttribute.Id),
                companyAttribute);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.CompanyAttributes.Deleted"));
            return RedirectToAction("List");
        }

        #endregion

        #region Company attribute values

        [HttpPost]
        public virtual async Task<IActionResult> ValueList(CompanyAttributeValueSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return await AccessDeniedDataTablesJson();

            //try to get a company attribute with the specified id
            var companyAttribute = await _companyAttributeService.GetCompanyAttributeByIdAsync(searchModel.CompanyAttributeId)
                ?? throw new ArgumentException("No company attribute found with the specified id");

            //prepare model
            var model = await _companyAttributeModelFactory.PrepareCompanyAttributeValueListModelAsync(searchModel, companyAttribute);

            return Json(model);
        }

        public virtual async Task<IActionResult> ValueCreatePopup(int companyAttributeId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            //try to get a company attribute with the specified id
            var companyAttribute = await _companyAttributeService.GetCompanyAttributeByIdAsync(companyAttributeId);
            if (companyAttribute == null)
                return RedirectToAction("List");

            //prepare model
            var model = await _companyAttributeModelFactory
                .PrepareCompanyAttributeValueModelAsync(new CompanyAttributeValueModel(), companyAttribute, null);

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/CompanyAttribute/ValueCreatePopup.cshtml", model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ValueCreatePopup(CompanyAttributeValueModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            //try to get a company attribute with the specified id
            var companyAttribute = await _companyAttributeService.GetCompanyAttributeByIdAsync(model.CompanyAttributeId);
            if (companyAttribute == null)
                return RedirectToAction("List");

            if (ModelState.IsValid)
            {
                var cav = model.ToEntity<CompanyAttributeValue>();
                await _companyAttributeService.InsertCompanyAttributeValueAsync(cav);

                //activity log
                await _companyActivityService.InsertActivityAsync("AddNewCompanyAttributeValue",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddNewCompanyAttributeValue"), cav.Id), cav);

                await UpdateValueLocalesAsync(cav, model);

                ViewBag.RefreshPage = true;

                return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/CompanyAttribute/ValueCreatePopup.cshtml", model);
            }

            //prepare model
            model = await _companyAttributeModelFactory.PrepareCompanyAttributeValueModelAsync(model, companyAttribute, null, true);

            //if we got this far, something failed, redisplay form
            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/CompanyAttribute/List.cshtml", model);
        }

        public virtual async Task<IActionResult> ValueEditPopup(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            //try to get a company attribute value with the specified id
            var companyAttributeValue = await _companyAttributeService.GetCompanyAttributeValueByIdAsync(id);
            if (companyAttributeValue == null)
                return RedirectToAction("List");

            //try to get a company attribute with the specified id
            var companyAttribute = await _companyAttributeService.GetCompanyAttributeByIdAsync(companyAttributeValue.CompanyAttributeId);
            if (companyAttribute == null)
                return RedirectToAction("List");

            //prepare model
            var model = await _companyAttributeModelFactory.PrepareCompanyAttributeValueModelAsync(null, companyAttribute, companyAttributeValue);

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/CompanyAttribute/ValueEditPopup.cshtml", model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ValueEditPopup(CompanyAttributeValueModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            //try to get a company attribute value with the specified id
            var companyAttributeValue = await _companyAttributeService.GetCompanyAttributeValueByIdAsync(model.Id);
            if (companyAttributeValue == null)
                return RedirectToAction("List");

            //try to get a company attribute with the specified id
            var companyAttribute = await _companyAttributeService.GetCompanyAttributeByIdAsync(companyAttributeValue.CompanyAttributeId);
            if (companyAttribute == null)
                return RedirectToAction("List");

            if (ModelState.IsValid)
            {
                companyAttributeValue = model.ToEntity(companyAttributeValue);
                await _companyAttributeService.UpdateCompanyAttributeValueAsync(companyAttributeValue);

                //activity log
                await _companyActivityService.InsertActivityAsync("EditCompanyAttributeValue",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.EditCompanyAttributeValue"), companyAttributeValue.Id),
                    companyAttributeValue);

                await UpdateValueLocalesAsync(companyAttributeValue, model);

                ViewBag.RefreshPage = true;

                return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/CompanyAttribute/ValueEditPopup.cshtml", model);
            }

            //prepare model
            model = await _companyAttributeModelFactory.PrepareCompanyAttributeValueModelAsync(model, companyAttribute, companyAttributeValue, true);

            //if we got this far, something failed, redisplay form
            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/CompanyAttribute/List.cshtml", model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ValueDelete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            //try to get a company attribute value with the specified id
            var companyAttributeValue = await _companyAttributeService.GetCompanyAttributeValueByIdAsync(id)
                ?? throw new ArgumentException("No company attribute value found with the specified id", nameof(id));

            await _companyAttributeService.DeleteCompanyAttributeValueAsync(companyAttributeValue);

            //activity log
            await _companyActivityService.InsertActivityAsync("DeleteCompanyAttributeValue",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteCompanyAttributeValue"), companyAttributeValue.Id),
                companyAttributeValue);

            return new NullJsonResult();
        }

        #endregion
    }
}