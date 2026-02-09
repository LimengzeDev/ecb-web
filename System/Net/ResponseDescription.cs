using System;
using System.Text;

namespace System.Net
{
	// Token: 0x02000199 RID: 409
	internal class ResponseDescription
	{
		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000FE3 RID: 4067 RVA: 0x000534D8 File Offset: 0x000516D8
		internal bool PositiveIntermediate
		{
			get
			{
				return this.Status >= 100 && this.Status <= 199;
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000FE4 RID: 4068 RVA: 0x000534F6 File Offset: 0x000516F6
		internal bool PositiveCompletion
		{
			get
			{
				return this.Status >= 200 && this.Status <= 299;
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000FE5 RID: 4069 RVA: 0x00053517 File Offset: 0x00051717
		internal bool TransientFailure
		{
			get
			{
				return this.Status >= 400 && this.Status <= 499;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000FE6 RID: 4070 RVA: 0x00053538 File Offset: 0x00051738
		internal bool PermanentFailure
		{
			get
			{
				return this.Status >= 500 && this.Status <= 599;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000FE7 RID: 4071 RVA: 0x00053559 File Offset: 0x00051759
		internal bool InvalidStatusCode
		{
			get
			{
				return this.Status < 100 || this.Status > 599;
			}
		}

		// Token: 0x040012EE RID: 4846
		internal const int NoStatus = -1;

		// Token: 0x040012EF RID: 4847
		internal bool Multiline;

		// Token: 0x040012F0 RID: 4848
		internal int Status = -1;

		// Token: 0x040012F1 RID: 4849
		internal string StatusDescription;

		// Token: 0x040012F2 RID: 4850
		internal StringBuilder StatusBuffer = new StringBuilder();

		// Token: 0x040012F3 RID: 4851
		internal string StatusCodeString;
	}
}
