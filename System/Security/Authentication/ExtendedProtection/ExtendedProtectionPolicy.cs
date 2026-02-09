using System;
using System.Collections;
using System.ComponentModel;
using System.Net;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;

namespace System.Security.Authentication.ExtendedProtection
{
	// Token: 0x02000441 RID: 1089
	[TypeConverter(typeof(ExtendedProtectionPolicyTypeConverter))]
	[Serializable]
	public class ExtendedProtectionPolicy : ISerializable
	{
		// Token: 0x06002879 RID: 10361 RVA: 0x000B9AD8 File Offset: 0x000B7CD8
		public ExtendedProtectionPolicy(PolicyEnforcement policyEnforcement, ProtectionScenario protectionScenario, ServiceNameCollection customServiceNames)
		{
			if (policyEnforcement == PolicyEnforcement.Never)
			{
				throw new ArgumentException(SR.GetString("security_ExtendedProtectionPolicy_UseDifferentConstructorForNever"), "policyEnforcement");
			}
			if (customServiceNames != null && customServiceNames.Count == 0)
			{
				throw new ArgumentException(SR.GetString("security_ExtendedProtectionPolicy_NoEmptyServiceNameCollection"), "customServiceNames");
			}
			this.policyEnforcement = policyEnforcement;
			this.protectionScenario = protectionScenario;
			this.customServiceNames = customServiceNames;
		}

		// Token: 0x0600287A RID: 10362 RVA: 0x000B9B38 File Offset: 0x000B7D38
		public ExtendedProtectionPolicy(PolicyEnforcement policyEnforcement, ProtectionScenario protectionScenario, ICollection customServiceNames) : this(policyEnforcement, protectionScenario, (customServiceNames == null) ? null : new ServiceNameCollection(customServiceNames))
		{
		}

		// Token: 0x0600287B RID: 10363 RVA: 0x000B9B50 File Offset: 0x000B7D50
		public ExtendedProtectionPolicy(PolicyEnforcement policyEnforcement, ChannelBinding customChannelBinding)
		{
			if (policyEnforcement == PolicyEnforcement.Never)
			{
				throw new ArgumentException(SR.GetString("security_ExtendedProtectionPolicy_UseDifferentConstructorForNever"), "policyEnforcement");
			}
			if (customChannelBinding == null)
			{
				throw new ArgumentNullException("customChannelBinding");
			}
			this.policyEnforcement = policyEnforcement;
			this.protectionScenario = ProtectionScenario.TransportSelected;
			this.customChannelBinding = customChannelBinding;
		}

		// Token: 0x0600287C RID: 10364 RVA: 0x000B9B9E File Offset: 0x000B7D9E
		public ExtendedProtectionPolicy(PolicyEnforcement policyEnforcement)
		{
			this.policyEnforcement = policyEnforcement;
			this.protectionScenario = ProtectionScenario.TransportSelected;
		}

		// Token: 0x0600287D RID: 10365 RVA: 0x000B9BB4 File Offset: 0x000B7DB4
		protected ExtendedProtectionPolicy(SerializationInfo info, StreamingContext context)
		{
			this.policyEnforcement = (PolicyEnforcement)info.GetInt32("policyEnforcement");
			this.protectionScenario = (ProtectionScenario)info.GetInt32("protectionScenario");
			this.customServiceNames = (ServiceNameCollection)info.GetValue("customServiceNames", typeof(ServiceNameCollection));
			byte[] array = (byte[])info.GetValue("customChannelBinding", typeof(byte[]));
			if (array != null)
			{
				this.customChannelBinding = SafeLocalFreeChannelBinding.LocalAlloc(array.Length);
				Marshal.Copy(array, 0, this.customChannelBinding.DangerousGetHandle(), array.Length);
			}
		}

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x0600287E RID: 10366 RVA: 0x000B9C4A File Offset: 0x000B7E4A
		public ServiceNameCollection CustomServiceNames
		{
			get
			{
				return this.customServiceNames;
			}
		}

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x0600287F RID: 10367 RVA: 0x000B9C52 File Offset: 0x000B7E52
		public PolicyEnforcement PolicyEnforcement
		{
			get
			{
				return this.policyEnforcement;
			}
		}

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06002880 RID: 10368 RVA: 0x000B9C5A File Offset: 0x000B7E5A
		public ProtectionScenario ProtectionScenario
		{
			get
			{
				return this.protectionScenario;
			}
		}

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06002881 RID: 10369 RVA: 0x000B9C62 File Offset: 0x000B7E62
		public ChannelBinding CustomChannelBinding
		{
			get
			{
				return this.customChannelBinding;
			}
		}

		// Token: 0x06002882 RID: 10370 RVA: 0x000B9C6C File Offset: 0x000B7E6C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ProtectionScenario=");
			stringBuilder.Append(this.protectionScenario.ToString());
			stringBuilder.Append("; PolicyEnforcement=");
			stringBuilder.Append(this.policyEnforcement.ToString());
			stringBuilder.Append("; CustomChannelBinding=");
			if (this.customChannelBinding == null)
			{
				stringBuilder.Append("<null>");
			}
			else
			{
				stringBuilder.Append(this.customChannelBinding.ToString());
			}
			stringBuilder.Append("; ServiceNames=");
			if (this.customServiceNames == null)
			{
				stringBuilder.Append("<null>");
			}
			else
			{
				bool flag = true;
				foreach (object obj in this.customServiceNames)
				{
					string value = (string)obj;
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append(value);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06002883 RID: 10371 RVA: 0x000B9D88 File Offset: 0x000B7F88
		public static bool OSSupportsExtendedProtection
		{
			get
			{
				return AuthenticationManager.OSSupportsExtendedProtection;
			}
		}

		// Token: 0x06002884 RID: 10372 RVA: 0x000B9D90 File Offset: 0x000B7F90
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("policyEnforcement", (int)this.policyEnforcement);
			info.AddValue("protectionScenario", (int)this.protectionScenario);
			info.AddValue("customServiceNames", this.customServiceNames, typeof(ServiceNameCollection));
			if (this.customChannelBinding == null)
			{
				info.AddValue("customChannelBinding", null, typeof(byte[]));
				return;
			}
			byte[] array = new byte[this.customChannelBinding.Size];
			Marshal.Copy(this.customChannelBinding.DangerousGetHandle(), array, 0, this.customChannelBinding.Size);
			info.AddValue("customChannelBinding", array, typeof(byte[]));
		}

		// Token: 0x04002241 RID: 8769
		private const string policyEnforcementName = "policyEnforcement";

		// Token: 0x04002242 RID: 8770
		private const string protectionScenarioName = "protectionScenario";

		// Token: 0x04002243 RID: 8771
		private const string customServiceNamesName = "customServiceNames";

		// Token: 0x04002244 RID: 8772
		private const string customChannelBindingName = "customChannelBinding";

		// Token: 0x04002245 RID: 8773
		private ServiceNameCollection customServiceNames;

		// Token: 0x04002246 RID: 8774
		private PolicyEnforcement policyEnforcement;

		// Token: 0x04002247 RID: 8775
		private ProtectionScenario protectionScenario;

		// Token: 0x04002248 RID: 8776
		private ChannelBinding customChannelBinding;
	}
}
