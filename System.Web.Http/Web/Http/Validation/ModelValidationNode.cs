using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding;
using System.Web.Http.Properties;

namespace System.Web.Http.Validation
{
	// Token: 0x020000F2 RID: 242
	public sealed class ModelValidationNode
	{
		// Token: 0x06000618 RID: 1560 RVA: 0x00015D23 File Offset: 0x00013F23
		public ModelValidationNode(ModelMetadata modelMetadata, string modelStateKey) : this(modelMetadata, modelStateKey, null)
		{
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00015D30 File Offset: 0x00013F30
		public ModelValidationNode(ModelMetadata modelMetadata, string modelStateKey, IEnumerable<ModelValidationNode> childNodes)
		{
			if (modelMetadata == null)
			{
				throw Error.ArgumentNull("modelMetadata");
			}
			if (modelStateKey == null)
			{
				throw Error.ArgumentNull("modelStateKey");
			}
			this.ModelMetadata = modelMetadata;
			this.ModelStateKey = modelStateKey;
			this.ChildNodes = ((childNodes != null) ? childNodes.ToList<ModelValidationNode>() : new List<ModelValidationNode>());
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600061A RID: 1562 RVA: 0x00015D84 File Offset: 0x00013F84
		// (remove) Token: 0x0600061B RID: 1563 RVA: 0x00015DBC File Offset: 0x00013FBC
		public event EventHandler<ModelValidatedEventArgs> Validated;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600061C RID: 1564 RVA: 0x00015DF4 File Offset: 0x00013FF4
		// (remove) Token: 0x0600061D RID: 1565 RVA: 0x00015E2C File Offset: 0x0001402C
		public event EventHandler<ModelValidatingEventArgs> Validating;

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x00015E61 File Offset: 0x00014061
		// (set) Token: 0x0600061F RID: 1567 RVA: 0x00015E69 File Offset: 0x00014069
		public ICollection<ModelValidationNode> ChildNodes { get; private set; }

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x00015E72 File Offset: 0x00014072
		// (set) Token: 0x06000621 RID: 1569 RVA: 0x00015E7A File Offset: 0x0001407A
		public ModelMetadata ModelMetadata { get; private set; }

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x00015E83 File Offset: 0x00014083
		// (set) Token: 0x06000623 RID: 1571 RVA: 0x00015E8B File Offset: 0x0001408B
		public string ModelStateKey { get; private set; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x00015E94 File Offset: 0x00014094
		// (set) Token: 0x06000625 RID: 1573 RVA: 0x00015E9C File Offset: 0x0001409C
		public bool ValidateAllProperties { get; set; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x00015EA5 File Offset: 0x000140A5
		// (set) Token: 0x06000627 RID: 1575 RVA: 0x00015EAD File Offset: 0x000140AD
		public bool SuppressValidation { get; set; }

		// Token: 0x06000628 RID: 1576 RVA: 0x00015EB8 File Offset: 0x000140B8
		public void CombineWith(ModelValidationNode otherNode)
		{
			if (otherNode != null && !otherNode.SuppressValidation)
			{
				this.Validated += otherNode.Validated;
				this.Validating += otherNode.Validating;
				foreach (ModelValidationNode item in otherNode.ChildNodes)
				{
					this.ChildNodes.Add(item);
				}
			}
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00015F30 File Offset: 0x00014130
		private void OnValidated(ModelValidatedEventArgs e)
		{
			EventHandler<ModelValidatedEventArgs> validated = this.Validated;
			if (validated != null)
			{
				validated(this, e);
			}
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00015F50 File Offset: 0x00014150
		private void OnValidating(ModelValidatingEventArgs e)
		{
			EventHandler<ModelValidatingEventArgs> validating = this.Validating;
			if (validating != null)
			{
				validating(this, e);
			}
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00015F70 File Offset: 0x00014170
		private object TryConvertContainerToMetadataType(ModelValidationNode parentNode)
		{
			if (parentNode != null)
			{
				object model = parentNode.ModelMetadata.Model;
				if (model != null)
				{
					Type containerType = this.ModelMetadata.ContainerType;
					if (containerType != null && containerType.IsInstanceOfType(model))
					{
						return model;
					}
				}
			}
			return null;
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00015FB0 File Offset: 0x000141B0
		public void Validate(HttpActionContext actionContext)
		{
			this.Validate(actionContext, null);
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x00015FBC File Offset: 0x000141BC
		public void Validate(HttpActionContext actionContext, ModelValidationNode parentNode)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			if (this.SuppressValidation)
			{
				return;
			}
			ModelValidatingEventArgs modelValidatingEventArgs = new ModelValidatingEventArgs(actionContext, parentNode);
			this.OnValidating(modelValidatingEventArgs);
			if (modelValidatingEventArgs.Cancel)
			{
				return;
			}
			this.ValidateChildren(actionContext);
			this.ValidateThis(actionContext, parentNode);
			ModelValidatedEventArgs e = new ModelValidatedEventArgs(actionContext, parentNode);
			this.OnValidated(e);
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x00016018 File Offset: 0x00014218
		private void ValidateChildren(HttpActionContext actionContext)
		{
			foreach (ModelValidationNode modelValidationNode in this.ChildNodes)
			{
				modelValidationNode.Validate(actionContext, this);
			}
			if (this.ValidateAllProperties)
			{
				this.ValidateProperties(actionContext);
			}
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x00016088 File Offset: 0x00014288
		private void ValidateProperties(HttpActionContext actionContext)
		{
			ModelStateDictionary modelState = actionContext.ModelState;
			object model = this.ModelMetadata.Model;
			ModelMetadata metadataForType = actionContext.GetMetadataProvider().GetMetadataForType(() => model, this.ModelMetadata.ModelType);
			foreach (ModelMetadata modelMetadata in metadataForType.Properties)
			{
				string text = ModelBindingHelper.CreatePropertyModelName(this.ModelStateKey, modelMetadata.PropertyName);
				if (modelState.IsValidField(text))
				{
					foreach (ModelValidator modelValidator in actionContext.GetValidators(modelMetadata))
					{
						foreach (ModelValidationResult modelValidationResult in modelValidator.Validate(modelMetadata, model))
						{
							string key = ModelBindingHelper.CreatePropertyModelName(text, modelValidationResult.MemberName);
							modelState.AddModelError(key, modelValidationResult.Message);
						}
					}
				}
			}
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x000161DC File Offset: 0x000143DC
		private void ValidateThis(HttpActionContext actionContext, ModelValidationNode parentNode)
		{
			ModelStateDictionary modelState = actionContext.ModelState;
			if (!modelState.IsValidField(this.ModelStateKey))
			{
				return;
			}
			if (parentNode == null && this.ModelMetadata.Model == null)
			{
				string key = ModelBindingHelper.CreatePropertyModelName(this.ModelStateKey, this.ModelMetadata.GetDisplayName());
				modelState.AddModelError(key, SRResources.Validation_ValueNotFound);
				return;
			}
			this._validators = actionContext.GetValidators(this.ModelMetadata);
			object container = this.TryConvertContainerToMetadataType(parentNode);
			foreach (ModelValidator modelValidator in this._validators)
			{
				foreach (ModelValidationResult modelValidationResult in modelValidator.Validate(this.ModelMetadata, container))
				{
					string key2 = ModelBindingHelper.CreatePropertyModelName(this.ModelStateKey, modelValidationResult.MemberName);
					modelState.AddModelError(key2, modelValidationResult.Message);
				}
			}
		}

		// Token: 0x040001E1 RID: 481
		private IEnumerable<ModelValidator> _validators;
	}
}
