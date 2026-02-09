using System;
using YunEdu.Common;

namespace XSDA.Common
{
	// Token: 0x02000002 RID: 2
	public class CommonEnum
	{
		// Token: 0x02000003 RID: 3
		public enum CommentType
		{
			// Token: 0x04000002 RID: 2
			[EnumDescription("学期寄语")]
			TermMsg = 1,
			// Token: 0x04000003 RID: 3
			[EnumDescription("期末评价")]
			FinalComment
		}

		// Token: 0x02000004 RID: 4
		public enum CreatorType
		{
			// Token: 0x04000005 RID: 5
			[EnumDescription("学生")]
			Students = 1,
			// Token: 0x04000006 RID: 6
			[EnumDescription("家长")]
			Parents,
			// Token: 0x04000007 RID: 7
			[EnumDescription("班主任")]
			ClassTeacher
		}

		// Token: 0x02000005 RID: 5
		public enum FileType
		{
			// Token: 0x04000009 RID: 9
			[EnumDescription("images")]
			images = 1,
			// Token: 0x0400000A RID: 10
			[EnumDescription("flashs")]
			flashs,
			// Token: 0x0400000B RID: 11
			[EnumDescription("files")]
			files,
			// Token: 0x0400000C RID: 12
			[EnumDescription("videos")]
			videos,
			// Token: 0x0400000D RID: 13
			[EnumDescription("audios")]
			audios,
			// Token: 0x0400000E RID: 14
			[EnumDescription("others")]
			others
		}

		// Token: 0x02000006 RID: 6
		public enum CatalogModule
		{
			// Token: 0x04000010 RID: 16
			[EnumDescription("学期寄语")]
			xueqi_comment = 1,
			// Token: 0x04000011 RID: 17
			[EnumDescription("期末评价")]
			qimo_coment,
			// Token: 0x04000012 RID: 18
			[EnumDescription("特色活动")]
			featured_activities,
			// Token: 0x04000013 RID: 19
			[EnumDescription("成长记录")]
			grow_records,
			// Token: 0x04000014 RID: 20
			[EnumDescription("学生荣誉")]
			student_honor,
			// Token: 0x04000015 RID: 21
			[EnumDescription("养成教育记录")]
			edu_records,
			// Token: 0x04000016 RID: 22
			[EnumDescription("综合素质评价")]
			student_eval
		}

		// Token: 0x02000007 RID: 7
		public enum ecb_ScoreType
		{
			// Token: 0x04000018 RID: 24
			[EnumDescription("风采")]
			Activity = 1,
			// Token: 0x04000019 RID: 25
			[EnumDescription("荣誉")]
			Honors,
			// Token: 0x0400001A RID: 26
			[EnumDescription("作品")]
			Works,
			// Token: 0x0400001B RID: 27
			[EnumDescription("表扬")]
			Praise
		}
	}
}
