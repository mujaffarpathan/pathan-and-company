using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UksFinanceReact.Server.Data;

namespace UksFinanceReact.Server.Controllers
{
	[Route("api/")]
	[ApiController]
	public class NavController(FinanceContext db, UserManager<IdentityUser> um) : ControllerBase
	{
		[HttpGet("nav/{role}")]
		public object Menu(string role)
		{
			try
			{
				List<object> navMenu = [];
				var menus = db.TblNavMenus.Where(x => x.Role == role).ToList();
				//int l1Count = menus.Where(x => x.Icon != null && x.MenuLevel == 1).Count();

				foreach (var m1 in menus.Where(x => x.MenuLevel == 1 && x.Icon != null).OrderBy(x => x.Position))
				{
					var submenus = menus.Where(x => x.MenuLevel == 2 && x.ParentId == m1.Id).OrderBy(x => x.Position)
						.Select(x => new { x.Id, x.Icon, x.Pathname, x.Title, x.Position, }).ToList();
					navMenu.Add(submenus.Count > 0 ?
						new { m1.Id, m1.Icon, m1.Title, SubMenu = submenus, m1.Position, m1.Pathname }
						: new { m1.Id, m1.Icon, m1.Title, m1.Position, m1.Pathname });
					var divider = menus.Where(x => x.ParentId == m1.Id && x.Icon == null);
					if (divider.Any()) navMenu.Add(divider.Single().Title ?? "");
				}
				return navMenu;
			}
			catch { return Enumerable.Empty<object>(); }
		}

		[HttpGet("nav2/{role}")]
		public object Menu2(string role)
		{
			try
			{
				List<object> navMenu = [];
				var menus = db.TblNavMenus.Where(x => x.Role == role).ToList();
				//int l1Count = menus.Where(x => x.Icon != null && x.MenuLevel == 1).Count();

				foreach (var m1 in menus.Where(x => x.MenuLevel == 1 && x.Icon != null).OrderBy(x => x.Position))
				{
					var submenus = menus.Where(x => x.MenuLevel == 2 && x.ParentId == m1.Id).OrderBy(x => x.Position)
						.Select(x => new { x.Id, x.Icon, x.Pathname, x.Title, x.Position, }).ToList();
					navMenu.Add(submenus.Count > 0 ?
						new { m1.Id, m1.Icon, m1.Title, SubMenu = submenus, m1.Position }
						: new { m1.Id, m1.Icon, m1.Title, m1.Position });
					var divider = menus.Where(x => x.ParentId == m1.Id && x.Icon == null);
					if (divider.Any()) navMenu.Add(new { divider.First().Id, Title = divider.Single().Title ?? "" });
				}
				return navMenu;
			}
			catch { return Enumerable.Empty<object>(); }
		}

		[HttpGet("remove_nav/{id}")]
		public object RemoveMenu(int id)
		{
			try
			{
				db.TblNavMenus.RemoveRange(db.TblNavMenus.Where(x => x.ParentId == id));
				db.TblNavMenus.Remove(db.TblNavMenus.Where(x => x.Id == id).Single());
				db.SaveChanges();
				return new { e = false, d = "Delete Successful" };
			}
			catch { return new { e = true, d = "Delete Failed" }; }
		}

		[HttpGet("nav_users")]
		public object AllUsers() { try { return um.Users.Select(x => new { x.Id, x.UserName }); } catch { return Enumerable.Empty<object>(); } }

		[HttpPost("add_nav")]
		public object AddNav([FromBody] AddNavMenu anm)
		{
			try
			{
				TblNavMenu tblNavMenu;
				if (anm.Title == "divider") { tblNavMenu = new() { Title = anm.Title, MenuLevel = 1, Role = "Admin", ParentId = anm.Id, }; }
				else if (anm.Id == -1) { tblNavMenu = new() { Icon = anm.Icon, Title = anm.Title, MenuLevel = 1, Role = "Admin" }; }
				else
				{
					var menuLevel = db.TblNavMenus.Where(x => x.Id == anm.Id).Single().MenuLevel + 1;
					tblNavMenu = new()
					{
						Icon = anm.Icon,
						Title = anm.Title,
						Pathname = anm.Path,
						ParentId = anm.Id,
						MenuLevel = menuLevel,
						Role = "Admin"
					};
				}
				db.TblNavMenus.Add(tblNavMenu);
				var v = db.SaveChanges();
				return new { d = "Saved successfully", v };
			}
			catch { return Enumerable.Empty<object>(); }
		}

		[HttpPost("edit_nav")]
		public object EditNav([FromBody] AddNavMenu anm)
		{
			try
			{
				TblNavMenu tblNavMenu = db.TblNavMenus.Where(x => x.Id == anm.Id).Single();
				tblNavMenu.Icon = anm.Icon;
				tblNavMenu.Title = anm.Title;
				tblNavMenu.Pathname = anm.Path;

				var v = db.SaveChanges();
				return new { d = "Updated successfully", v };
			}
			catch { return Enumerable.Empty<object>(); }
		}

		public class AddNavMenu
		{
			public int Id { get; set; }
			public required string Icon { get; set; }
			public required string Title { get; set; }
			public required string Path { get; set; }
		}

		public class MenuPosition
		{
			public int Id { get; set; }
			public int Position { get; set; }
		}
		[HttpPost("change_nav_position")]
		public object ChangeMenuPosition([FromBody] MenuPosition mp)
		{
			try
			{
				var menu = db.TblNavMenus.Where(x => x.Id == mp.Id).Single();
				menu.Position = mp.Position;
				db.SaveChanges();
				return new { e = false, d = "Position Changed Successful" };
			}
			catch { return new { e = true, d = "Position Changed Failed" }; }
		}
	}

	public class Menu
	{
		public required string Icon { get; set; }
		public required string Title { get; set; }
		[JsonIgnore]
		public string Pathname { get; set; }
		public Menu[]? SubMenu { get; set; }
		public bool Ignore { get; set; }
		public bool Hidden { get; set; }
	}
}
