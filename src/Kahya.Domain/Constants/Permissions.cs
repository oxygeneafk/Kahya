namespace Kahya.Domain.Constants;

public static class Permissions
{
    // Müşteriler
    public const string CustomersView = "Customers.View";
    public const string CustomersCreate = "Customers.Create";
    public const string CustomersEdit = "Customers.Edit";
    public const string CustomersDelete = "Customers.Delete";

    // Sözleşmeler
    public const string ContractsView = "Contracts.View";
    public const string ContractsCreate = "Contracts.Create";
    public const string ContractsEdit = "Contracts.Edit";
    public const string ContractsDelete = "Contracts.Delete";

    // Görevler
    public const string TasksView = "Tasks.View";
    public const string TasksCreate = "Tasks.Create";
    public const string TasksEdit = "Tasks.Edit";
    public const string TasksAssign = "Tasks.Assign";

    // Notlar
    public const string NotesView = "Notes.View";
    public const string NotesCreate = "Notes.Create";
    public const string NotesEdit = "Notes.Edit";

    // Raporlar
    public const string ReportsView = "Reports.View";

    // Kullanıcılar
    public const string UsersView = "Users.View";
    public const string UsersCreate = "Users.Create";
    public const string UsersEdit = "Users.Edit";

    // Roller
    public const string RolesView = "Roles.View";
    public const string RolesCreate = "Roles.Create";
    public const string RolesEdit = "Roles.Edit";
    public const string RolesDelete = "Roles.Delete";

    // Dashboard
    public const string DashboardFull = "Dashboard.Full";
    public const string DashboardRevenue = "Dashboard.Revenue";

    public static readonly (string Key, string DisplayName, string Group)[] All =
    [
        (CustomersView, "Müşterileri Görüntüle", "Müşteriler"),
        (CustomersCreate, "Müşteri Ekle", "Müşteriler"),
        (CustomersEdit, "Müşteri Düzenle", "Müşteriler"),
        (CustomersDelete, "Müşteri Sil", "Müşteriler"),

        (ContractsView, "Sözleşmeleri Görüntüle", "Sözleşmeler"),
        (ContractsCreate, "Sözleşme Ekle", "Sözleşmeler"),
        (ContractsEdit, "Sözleşme Düzenle", "Sözleşmeler"),
        (ContractsDelete, "Sözleşme Sil", "Sözleşmeler"),

        (TasksView, "Görevleri Görüntüle", "Görevler"),
        (TasksCreate, "Görev Oluştur", "Görevler"),
        (TasksEdit, "Görev Düzenle", "Görevler"),
        (TasksAssign, "Görev Ata", "Görevler"),

        (NotesView, "Notları Görüntüle", "Notlar"),
        (NotesCreate, "Not Ekle", "Notlar"),
        (NotesEdit, "Not Düzenle", "Notlar"),

        (ReportsView, "Raporları Görüntüle", "Raporlar"),

        (UsersView, "Kullanıcıları Görüntüle", "Kullanıcılar"),
        (UsersCreate, "Kullanıcı Ekle", "Kullanıcılar"),
        (UsersEdit, "Kullanıcı Düzenle", "Kullanıcılar"),

        (RolesView, "Rolleri Görüntüle", "Roller"),
        (RolesCreate, "Rol Oluştur", "Roller"),
        (RolesEdit, "Rol Düzenle", "Roller"),
        (RolesDelete, "Rol Sil", "Roller"),

        (DashboardFull, "Tam Dashboard", "Dashboard"),
        (DashboardRevenue, "Gelir Bilgileri", "Dashboard"),
    ];
}
