using Localization.Resources.AbpUi;
using Abp.Localization;
using Volo.Abp.Account;
using Volo.Abp.SettingManagement;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Identity;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement.HttpApi;
using Volo.Abp.Localization;
using Volo.Abp.AuditLogging;
using Volo.Abp.LeptonXTheme.Management;

namespace Abp;

 [DependsOn(
    typeof(AbpApplicationContractsModule),
    typeof(AbpPermissionManagementHttpApiModule),
    typeof(AbpSettingManagementHttpApiModule),
    typeof(AbpIdentityHttpApiModule),
    typeof(AbpAccountAdminHttpApiModule),
    typeof(AbpAuditLoggingHttpApiModule),
    typeof(AbpAccountPublicHttpApiModule),
    typeof(LeptonXThemeManagementHttpApiModule),
    typeof(AbpFeatureManagementHttpApiModule)
    )]
public class AbpHttpApiModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        ConfigureLocalization();
    }

    private void ConfigureLocalization()
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<AbpResource>()
                .AddBaseTypes(
                    typeof(AbpUiResource)
                );
        });
    }
}
