using System;
using System.Reflection;

namespace System.Windows.Forms
{
	// Token: 0x0200023D RID: 573
	public abstract class FeatureSupport : IFeatureSupport
	{
		// Token: 0x06002201 RID: 8705 RVA: 0x000A61E7 File Offset: 0x000A43E7
		public static bool IsPresent(string featureClassName, string featureConstName)
		{
			return FeatureSupport.IsPresent(featureClassName, featureConstName, new Version(0, 0, 0, 0));
		}

		// Token: 0x06002202 RID: 8706 RVA: 0x000A61FC File Offset: 0x000A43FC
		public static bool IsPresent(string featureClassName, string featureConstName, Version minimumVersion)
		{
			object obj = null;
			Type type = null;
			try
			{
				type = Type.GetType(featureClassName);
			}
			catch (ArgumentException)
			{
			}
			if (type != null)
			{
				FieldInfo field = type.GetField(featureConstName);
				if (field != null)
				{
					obj = field.GetValue(null);
				}
			}
			if (obj != null && typeof(IFeatureSupport).IsAssignableFrom(type))
			{
				IFeatureSupport featureSupport = (IFeatureSupport)SecurityUtils.SecureCreateInstance(type);
				if (featureSupport != null)
				{
					return featureSupport.IsPresent(obj, minimumVersion);
				}
			}
			return false;
		}

		// Token: 0x06002203 RID: 8707 RVA: 0x000A627C File Offset: 0x000A447C
		public static Version GetVersionPresent(string featureClassName, string featureConstName)
		{
			object obj = null;
			Type type = null;
			try
			{
				type = Type.GetType(featureClassName);
			}
			catch (ArgumentException)
			{
			}
			if (type != null)
			{
				FieldInfo field = type.GetField(featureConstName);
				if (field != null)
				{
					obj = field.GetValue(null);
				}
			}
			if (obj != null)
			{
				IFeatureSupport featureSupport = (IFeatureSupport)SecurityUtils.SecureCreateInstance(type);
				if (featureSupport != null)
				{
					return featureSupport.GetVersionPresent(obj);
				}
			}
			return null;
		}

		// Token: 0x06002204 RID: 8708 RVA: 0x000A62E8 File Offset: 0x000A44E8
		public virtual bool IsPresent(object feature)
		{
			return this.IsPresent(feature, new Version(0, 0, 0, 0));
		}

		// Token: 0x06002205 RID: 8709 RVA: 0x000A62FC File Offset: 0x000A44FC
		public virtual bool IsPresent(object feature, Version minimumVersion)
		{
			Version versionPresent = this.GetVersionPresent(feature);
			return versionPresent != null && versionPresent.CompareTo(minimumVersion) >= 0;
		}

		// Token: 0x06002206 RID: 8710
		public abstract Version GetVersionPresent(object feature);
	}
}
