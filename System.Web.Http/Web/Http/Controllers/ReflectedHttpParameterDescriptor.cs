using System;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Web.Http.Internal;

namespace System.Web.Http.Controllers
{
	// Token: 0x02000093 RID: 147
	public class ReflectedHttpParameterDescriptor : HttpParameterDescriptor
	{
		// Token: 0x06000325 RID: 805 RVA: 0x0000CB48 File Offset: 0x0000AD48
		public ReflectedHttpParameterDescriptor(HttpActionDescriptor actionDescriptor, ParameterInfo parameterInfo) : base(actionDescriptor)
		{
			if (parameterInfo == null)
			{
				throw Error.ArgumentNull("parameterInfo");
			}
			this.ParameterInfo = parameterInfo;
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0000CB66 File Offset: 0x0000AD66
		public ReflectedHttpParameterDescriptor()
		{
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000327 RID: 807 RVA: 0x0000CB70 File Offset: 0x0000AD70
		public override object DefaultValue
		{
			get
			{
				object result;
				if (this.ParameterInfo.TryGetDefaultValue(out result))
				{
					return result;
				}
				return base.DefaultValue;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000328 RID: 808 RVA: 0x0000CB94 File Offset: 0x0000AD94
		// (set) Token: 0x06000329 RID: 809 RVA: 0x0000CB9C File Offset: 0x0000AD9C
		public ParameterInfo ParameterInfo
		{
			get
			{
				return this._parameterInfo;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._parameterInfo = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600032A RID: 810 RVA: 0x0000CBAE File Offset: 0x0000ADAE
		public override bool IsOptional
		{
			get
			{
				return this.ParameterInfo.IsOptional;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600032B RID: 811 RVA: 0x0000CBBB File Offset: 0x0000ADBB
		public override string ParameterName
		{
			get
			{
				return this.ParameterInfo.Name;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600032C RID: 812 RVA: 0x0000CBC8 File Offset: 0x0000ADC8
		public override Type ParameterType
		{
			get
			{
				return this.ParameterInfo.ParameterType;
			}
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0000CBD8 File Offset: 0x0000ADD8
		public override Collection<T> GetCustomAttributes<T>()
		{
			bool inherit = false;
			return new Collection<T>(this.ParameterInfo.GetCustomAttributes(inherit));
		}

		// Token: 0x040000E8 RID: 232
		private ParameterInfo _parameterInfo;
	}
}
