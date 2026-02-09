using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000272 RID: 626
	internal class HtmlToClrEventProxy : IReflect
	{
		// Token: 0x060025CB RID: 9675 RVA: 0x000B4C08 File Offset: 0x000B2E08
		public HtmlToClrEventProxy(object sender, string eventName, EventHandler eventHandler)
		{
			this.eventHandler = eventHandler;
			this.eventName = eventName;
			Type typeFromHandle = typeof(HtmlToClrEventProxy);
			this.typeIReflectImplementation = typeFromHandle;
		}

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x060025CC RID: 9676 RVA: 0x000B4C3B File Offset: 0x000B2E3B
		public string EventName
		{
			get
			{
				return this.eventName;
			}
		}

		// Token: 0x060025CD RID: 9677 RVA: 0x000B4C43 File Offset: 0x000B2E43
		[DispId(0)]
		public void OnHtmlEvent()
		{
			this.InvokeClrEvent();
		}

		// Token: 0x060025CE RID: 9678 RVA: 0x000B4C4B File Offset: 0x000B2E4B
		private void InvokeClrEvent()
		{
			if (this.eventHandler != null)
			{
				this.eventHandler(this.sender, EventArgs.Empty);
			}
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x060025CF RID: 9679 RVA: 0x000B4C6B File Offset: 0x000B2E6B
		Type IReflect.UnderlyingSystemType
		{
			get
			{
				return this.typeIReflectImplementation.UnderlyingSystemType;
			}
		}

		// Token: 0x060025D0 RID: 9680 RVA: 0x000B4C78 File Offset: 0x000B2E78
		FieldInfo IReflect.GetField(string name, BindingFlags bindingAttr)
		{
			return this.typeIReflectImplementation.GetField(name, bindingAttr);
		}

		// Token: 0x060025D1 RID: 9681 RVA: 0x000B4C87 File Offset: 0x000B2E87
		FieldInfo[] IReflect.GetFields(BindingFlags bindingAttr)
		{
			return this.typeIReflectImplementation.GetFields(bindingAttr);
		}

		// Token: 0x060025D2 RID: 9682 RVA: 0x000B4C95 File Offset: 0x000B2E95
		MemberInfo[] IReflect.GetMember(string name, BindingFlags bindingAttr)
		{
			return this.typeIReflectImplementation.GetMember(name, bindingAttr);
		}

		// Token: 0x060025D3 RID: 9683 RVA: 0x000B4CA4 File Offset: 0x000B2EA4
		MemberInfo[] IReflect.GetMembers(BindingFlags bindingAttr)
		{
			return this.typeIReflectImplementation.GetMembers(bindingAttr);
		}

		// Token: 0x060025D4 RID: 9684 RVA: 0x000B4CB2 File Offset: 0x000B2EB2
		MethodInfo IReflect.GetMethod(string name, BindingFlags bindingAttr)
		{
			return this.typeIReflectImplementation.GetMethod(name, bindingAttr);
		}

		// Token: 0x060025D5 RID: 9685 RVA: 0x000B4CC1 File Offset: 0x000B2EC1
		MethodInfo IReflect.GetMethod(string name, BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers)
		{
			return this.typeIReflectImplementation.GetMethod(name, bindingAttr, binder, types, modifiers);
		}

		// Token: 0x060025D6 RID: 9686 RVA: 0x000B4CD5 File Offset: 0x000B2ED5
		MethodInfo[] IReflect.GetMethods(BindingFlags bindingAttr)
		{
			return this.typeIReflectImplementation.GetMethods(bindingAttr);
		}

		// Token: 0x060025D7 RID: 9687 RVA: 0x000B4CE3 File Offset: 0x000B2EE3
		PropertyInfo[] IReflect.GetProperties(BindingFlags bindingAttr)
		{
			return this.typeIReflectImplementation.GetProperties(bindingAttr);
		}

		// Token: 0x060025D8 RID: 9688 RVA: 0x000B4CF1 File Offset: 0x000B2EF1
		PropertyInfo IReflect.GetProperty(string name, BindingFlags bindingAttr)
		{
			return this.typeIReflectImplementation.GetProperty(name, bindingAttr);
		}

		// Token: 0x060025D9 RID: 9689 RVA: 0x000B4D00 File Offset: 0x000B2F00
		PropertyInfo IReflect.GetProperty(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			return this.typeIReflectImplementation.GetProperty(name, bindingAttr, binder, returnType, types, modifiers);
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x000B4D18 File Offset: 0x000B2F18
		object IReflect.InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
		{
			if (name == "[DISPID=0]")
			{
				this.OnHtmlEvent();
				return null;
			}
			return this.typeIReflectImplementation.InvokeMember(name, invokeAttr, binder, target, args, modifiers, culture, namedParameters);
		}

		// Token: 0x04001020 RID: 4128
		private EventHandler eventHandler;

		// Token: 0x04001021 RID: 4129
		private IReflect typeIReflectImplementation;

		// Token: 0x04001022 RID: 4130
		private object sender;

		// Token: 0x04001023 RID: 4131
		private string eventName;
	}
}
