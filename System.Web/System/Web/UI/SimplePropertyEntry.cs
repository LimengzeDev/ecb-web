using System;
using System.CodeDom;
using System.Web.Compilation;

namespace System.Web.UI
{
	// Token: 0x020002F8 RID: 760
	public class SimplePropertyEntry : PropertyEntry
	{
		// Token: 0x06002324 RID: 8996 RVA: 0x00055117 File Offset: 0x00053317
		internal SimplePropertyEntry()
		{
		}

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x06002325 RID: 8997 RVA: 0x00072696 File Offset: 0x00070896
		// (set) Token: 0x06002326 RID: 8998 RVA: 0x0007269E File Offset: 0x0007089E
		public string PersistedValue
		{
			get
			{
				return this._persistedValue;
			}
			set
			{
				this._persistedValue = value;
			}
		}

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x06002327 RID: 8999 RVA: 0x000726A7 File Offset: 0x000708A7
		// (set) Token: 0x06002328 RID: 9000 RVA: 0x000726AF File Offset: 0x000708AF
		public bool UseSetAttribute
		{
			get
			{
				return this._useSetAttribute;
			}
			set
			{
				this._useSetAttribute = value;
			}
		}

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x06002329 RID: 9001 RVA: 0x000726B8 File Offset: 0x000708B8
		// (set) Token: 0x0600232A RID: 9002 RVA: 0x000726C0 File Offset: 0x000708C0
		public object Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x0600232B RID: 9003 RVA: 0x000726CC File Offset: 0x000708CC
		internal CodeStatement GetCodeStatement(BaseTemplateCodeDomTreeGenerator generator, CodeExpression ctrlRefExpr)
		{
			if (this.UseSetAttribute)
			{
				return new CodeExpressionStatement(new CodeMethodInvokeExpression(new CodeCastExpression(typeof(IAttributeAccessor), ctrlRefExpr), "SetAttribute", new CodeExpression[0])
				{
					Parameters = 
					{
						new CodePrimitiveExpression(base.Name),
						new CodePrimitiveExpression(this.Value)
					}
				});
			}
			CodeExpression left;
			if (base.PropertyInfo != null)
			{
				left = CodeDomUtility.BuildPropertyReferenceExpression(ctrlRefExpr, base.Name);
			}
			else
			{
				left = new CodeFieldReferenceExpression(ctrlRefExpr, base.Name);
			}
			CodeExpression right;
			if (base.Type == typeof(string))
			{
				right = generator.BuildStringPropertyExpression(this);
			}
			else
			{
				right = CodeDomUtility.GenerateExpressionForValue(base.PropertyInfo, this.Value, base.Type);
			}
			return new CodeAssignStatement(left, right);
		}

		// Token: 0x04001C9E RID: 7326
		private string _persistedValue;

		// Token: 0x04001C9F RID: 7327
		private bool _useSetAttribute;

		// Token: 0x04001CA0 RID: 7328
		private object _value;
	}
}
