using TransFlow.Operations.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace TransFlow.Operations.Permissions;

public class OperationsPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var operationsGroup = context.AddGroup(OperationsPermissions.GroupName, L("Permission:Operations"));

        var stationsPermission = operationsGroup.AddPermission(OperationsPermissions.Stations.Default, L("Permission:Stations"));
        stationsPermission.AddChild(OperationsPermissions.Stations.Create, L("Permission:Stations.Create"));
        stationsPermission.AddChild(OperationsPermissions.Stations.Edit, L("Permission:Stations.Edit"));
        stationsPermission.AddChild(OperationsPermissions.Stations.Delete, L("Permission:Stations.Delete"));
        stationsPermission.AddChild(OperationsPermissions.Stations.ToggleActive, L("Permission:Stations.ToggleActive"));

        var routesPermission = operationsGroup.AddPermission(OperationsPermissions.Routes.Default, L("Permission:Routes"));
        routesPermission.AddChild(OperationsPermissions.Routes.Create, L("Permission:Routes.Create"));
        routesPermission.AddChild(OperationsPermissions.Routes.Edit, L("Permission:Routes.Edit"));
        routesPermission.AddChild(OperationsPermissions.Routes.ToggleActive, L("Permission:Routes.ToggleActive"));

        var tripsPermission = operationsGroup.AddPermission(OperationsPermissions.Trips.Default, L("Permission:Trips"));
        tripsPermission.AddChild(OperationsPermissions.Trips.Create, L("Permission:Trips.Create"));
        tripsPermission.AddChild(OperationsPermissions.Trips.BulkGenerate, L("Permission:Trips.BulkGenerate"));
        tripsPermission.AddChild(OperationsPermissions.Trips.ChangeStatus, L("Permission:Trips.ChangeStatus"));
        tripsPermission.AddChild(OperationsPermissions.Trips.AssignResources, L("Permission:Trips.AssignResources"));

        var dispatchPermission = operationsGroup.AddPermission(OperationsPermissions.Dispatch.Default, L("Permission:Dispatch"));
        dispatchPermission.AddChild(OperationsPermissions.Dispatch.ManageLifecycle, L("Permission:Dispatch.ManageLifecycle"));
        dispatchPermission.AddChild(OperationsPermissions.Dispatch.ReportIssue, L("Permission:Dispatch.ReportIssue"));

        var manifestPermission = operationsGroup.AddPermission(OperationsPermissions.Manifest.Default, L("Permission:Manifest"));
        manifestPermission.AddChild(OperationsPermissions.Manifest.CheckIn, L("Permission:Manifest.CheckIn"));
        manifestPermission.AddChild(OperationsPermissions.Manifest.Print, L("Permission:Manifest.Print"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<OperationsResource>(name);
    }
}
