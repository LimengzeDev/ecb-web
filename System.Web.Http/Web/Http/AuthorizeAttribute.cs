using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Principal;
using System.Threading;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Web.Http.Properties;

namespace System.Web.Http
{
	// Token: 0x02000053 RID: 83
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
	public class AuthorizeAttribute : AuthorizationFilterAttribute
	{
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00008538 File Offset: 0x00006738
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x00008549 File Offset: 0x00006749
		public string Roles
		{
			get
			{
				return this._roles ?? string.Empty;
			}
			set
			{
				this._roles = value;
				this._rolesSplit = AuthorizeAttribute.SplitString(value);
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x0000855E File Offset: 0x0000675E
		public override object TypeId
		{
			get
			{
				return this._typeId;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x00008566 File Offset: 0x00006766
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x00008577 File Offset: 0x00006777
		public string Users
		{
			get
			{
				return this._users ?? string.Empty;
			}
			set
			{
				this._users = value;
				this._usersSplit = AuthorizeAttribute.SplitString(value);
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000858C File Offset: 0x0000678C
		protected virtual bool IsAuthorized(HttpActionContext actionContext)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			IPrincipal currentPrincipal = Thread.CurrentPrincipal;
			return currentPrincipal != null && currentPrincipal.Identity.IsAuthenticated && (this._usersSplit.Length <= 0 || this._usersSplit.Contains(currentPrincipal.Identity.Name, StringComparer.OrdinalIgnoreCase)) && (this._rolesSplit.Length <= 0 || this._rolesSplit.Any(new Func<string, bool>(currentPrincipal.IsInRole)));
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00008611 File Offset: 0x00006811
		public override void OnAuthorization(HttpActionContext actionContext)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			if (AuthorizeAttribute.SkipAuthorization(actionContext))
			{
				return;
			}
			if (!this.IsAuthorized(actionContext))
			{
				this.HandleUnauthorizedRequest(actionContext);
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000863A File Offset: 0x0000683A
		protected virtual void HandleUnauthorizedRequest(HttpActionContext actionContext)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			actionContext.Response = actionContext.ControllerContext.Request.CreateErrorResponse(HttpStatusCode.Unauthorized, SRResources.RequestNotAuthorized);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000866A File Offset: 0x0000686A
		private static bool SkipAuthorization(HttpActionContext actionContext)
		{
			return actionContext.ActionDescriptor.GetCustomAttributes<AllowAnonymousAttribute>().Any<AllowAnonymousAttribute>() || actionContext.ControllerContext.ControllerDescriptor.GetCustomAttributes<AllowAnonymousAttribute>().Any<AllowAnonymousAttribute>();
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x000087D4 File Offset: 0x000069D4
		internal static string[] SplitString(string original)
		{
			if (string.IsNullOrEmpty(original))
			{
				return AuthorizeAttribute._emptyArray;
			}
			IEnumerable<string> source = from piece in original.Split(new char[]
			{
				','
			})
			let trimmed = piece.Trim()
			where !string.IsNullOrEmpty(trimmed)
			select trimmed;
			return source.ToArray<string>();
		}

		// Token: 0x04000083 RID: 131
		private static readonly string[] _emptyArray = new string[0];

		// Token: 0x04000084 RID: 132
		private readonly object _typeId = new object();

		// Token: 0x04000085 RID: 133
		private string _roles;

		// Token: 0x04000086 RID: 134
		private string[] _rolesSplit = AuthorizeAttribute._emptyArray;

		// Token: 0x04000087 RID: 135
		private string _users;

		// Token: 0x04000088 RID: 136
		private string[] _usersSplit = AuthorizeAttribute._emptyArray;
	}
}
