using System;

namespace log4net.Util
{
	// Token: 0x02000111 RID: 273
	public sealed class ThreadContextStacks
	{
		// Token: 0x0600082E RID: 2094 RVA: 0x000200F9 File Offset: 0x0001F0F9
		internal ThreadContextStacks(ContextPropertiesBase properties)
		{
			this.m_properties = properties;
		}

		// Token: 0x170001BE RID: 446
		public ThreadContextStack this[string key]
		{
			get
			{
				object obj = this.m_properties[key];
				ThreadContextStack threadContextStack;
				if (obj == null)
				{
					threadContextStack = new ThreadContextStack();
					this.m_properties[key] = threadContextStack;
				}
				else
				{
					threadContextStack = (obj as ThreadContextStack);
					if (threadContextStack == null)
					{
						string text = SystemInfo.NullText;
						try
						{
							text = obj.ToString();
						}
						catch
						{
						}
						LogLog.Error(ThreadContextStacks.declaringType, string.Concat(new string[]
						{
							"ThreadContextStacks: Request for stack named [",
							key,
							"] failed because a property with the same name exists which is a [",
							obj.GetType().Name,
							"] with value [",
							text,
							"]"
						}));
						threadContextStack = new ThreadContextStack();
					}
				}
				return threadContextStack;
			}
		}

		// Token: 0x040002F9 RID: 761
		private readonly ContextPropertiesBase m_properties;

		// Token: 0x040002FA RID: 762
		private static readonly Type declaringType = typeof(ThreadContextStacks);
	}
}
