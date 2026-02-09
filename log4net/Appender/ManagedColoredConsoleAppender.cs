using System;
using System.Globalization;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x0200002E RID: 46
	public class ManagedColoredConsoleAppender : AppenderSkeleton
	{
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600019F RID: 415 RVA: 0x000073D0 File Offset: 0x000063D0
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x000073F8 File Offset: 0x000063F8
		public virtual string Target
		{
			get
			{
				return this.m_writeToErrorStream ? "Console.Error" : "Console.Out";
			}
			set
			{
				string strB = value.Trim();
				if (string.Compare("Console.Error", strB, true, CultureInfo.InvariantCulture) == 0)
				{
					this.m_writeToErrorStream = true;
				}
				else
				{
					this.m_writeToErrorStream = false;
				}
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000743C File Offset: 0x0000643C
		public void AddMapping(ManagedColoredConsoleAppender.LevelColors mapping)
		{
			this.m_levelMapping.Add(mapping);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000744C File Offset: 0x0000644C
		protected override void Append(LoggingEvent loggingEvent)
		{
			TextWriter textWriter;
			if (this.m_writeToErrorStream)
			{
				textWriter = Console.Error;
			}
			else
			{
				textWriter = Console.Out;
			}
			Console.ResetColor();
			ManagedColoredConsoleAppender.LevelColors levelColors = this.m_levelMapping.Lookup(loggingEvent.Level) as ManagedColoredConsoleAppender.LevelColors;
			if (levelColors != null)
			{
				if (levelColors.HasBackColor)
				{
					Console.BackgroundColor = levelColors.BackColor;
				}
				if (levelColors.HasForeColor)
				{
					Console.ForegroundColor = levelColors.ForeColor;
				}
			}
			string value = base.RenderLoggingEvent(loggingEvent);
			textWriter.Write(value);
			Console.ResetColor();
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x000074E4 File Offset: 0x000064E4
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x000074F7 File Offset: 0x000064F7
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			this.m_levelMapping.ActivateOptions();
		}

		// Token: 0x040000C0 RID: 192
		public const string ConsoleOut = "Console.Out";

		// Token: 0x040000C1 RID: 193
		public const string ConsoleError = "Console.Error";

		// Token: 0x040000C2 RID: 194
		private bool m_writeToErrorStream = false;

		// Token: 0x040000C3 RID: 195
		private LevelMapping m_levelMapping = new LevelMapping();

		// Token: 0x0200002F RID: 47
		public class LevelColors : LevelMappingEntry
		{
			// Token: 0x17000063 RID: 99
			// (get) Token: 0x060001A5 RID: 421 RVA: 0x00007510 File Offset: 0x00006510
			// (set) Token: 0x060001A6 RID: 422 RVA: 0x00007528 File Offset: 0x00006528
			public ConsoleColor ForeColor
			{
				get
				{
					return this.foreColor;
				}
				set
				{
					this.foreColor = value;
					this.hasForeColor = true;
				}
			}

			// Token: 0x17000064 RID: 100
			// (get) Token: 0x060001A7 RID: 423 RVA: 0x0000753C File Offset: 0x0000653C
			internal bool HasForeColor
			{
				get
				{
					return this.hasForeColor;
				}
			}

			// Token: 0x17000065 RID: 101
			// (get) Token: 0x060001A8 RID: 424 RVA: 0x00007554 File Offset: 0x00006554
			// (set) Token: 0x060001A9 RID: 425 RVA: 0x0000756C File Offset: 0x0000656C
			public ConsoleColor BackColor
			{
				get
				{
					return this.backColor;
				}
				set
				{
					this.backColor = value;
					this.hasBackColor = true;
				}
			}

			// Token: 0x17000066 RID: 102
			// (get) Token: 0x060001AA RID: 426 RVA: 0x00007580 File Offset: 0x00006580
			internal bool HasBackColor
			{
				get
				{
					return this.hasBackColor;
				}
			}

			// Token: 0x040000C4 RID: 196
			private ConsoleColor foreColor;

			// Token: 0x040000C5 RID: 197
			private bool hasForeColor;

			// Token: 0x040000C6 RID: 198
			private ConsoleColor backColor;

			// Token: 0x040000C7 RID: 199
			private bool hasBackColor;
		}
	}
}
