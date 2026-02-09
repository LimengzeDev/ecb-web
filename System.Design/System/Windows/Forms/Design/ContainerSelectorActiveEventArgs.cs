using System;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002A8 RID: 680
	internal class ContainerSelectorActiveEventArgs : EventArgs
	{
		// Token: 0x06001AB0 RID: 6832 RVA: 0x0009C1CC File Offset: 0x0009A3CC
		public ContainerSelectorActiveEventArgs(object component) : this(component, ContainerSelectorActiveEventArgsType.Mouse)
		{
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x0009C1D6 File Offset: 0x0009A3D6
		public ContainerSelectorActiveEventArgs(object component, ContainerSelectorActiveEventArgsType eventType)
		{
			this.component = component;
			this.eventType = eventType;
		}

		// Token: 0x04001605 RID: 5637
		private readonly object component;

		// Token: 0x04001606 RID: 5638
		private readonly ContainerSelectorActiveEventArgsType eventType;
	}
}
