using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000021 RID: 33
	public class ecb_news
	{
		// Token: 0x060001A8 RID: 424 RVA: 0x00018E9C File Offset: 0x0001709C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_news");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00018F00 File Offset: 0x00017100
		public bool Add(ecb_news model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_news(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,CategoryId,ImgUrl,Title,ZhaiYao,Content,Author,AddTime,UpdateUser,UpdateTime,Sort,IsPublish,IsTop,IsSlide,IsShowECB)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@CategoryId,@ImgUrl,@Title,@ZhaiYao,@Content,@Author,@AddTime,@UpdateUser,@UpdateTime,@Sort,@IsPublish,@IsTop,@IsSlide,@IsShowECB)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CategoryId", SqlDbType.Int, 4),
				new SqlParameter("@ImgUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@Title", SqlDbType.NVarChar, 255),
				new SqlParameter("@ZhaiYao", SqlDbType.NVarChar, 255),
				new SqlParameter("@Content", SqlDbType.NVarChar, -1),
				new SqlParameter("@Author", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AddTime", SqlDbType.DateTime),
				new SqlParameter("@UpdateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@Sort", SqlDbType.Int, 4),
				new SqlParameter("@IsPublish", SqlDbType.Int, 4),
				new SqlParameter("@IsTop", SqlDbType.Int, 4),
				new SqlParameter("@IsSlide", SqlDbType.Int, 4),
				new SqlParameter("@IsShowECB", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.CategoryId;
			array[4].Value = model.ImgUrl;
			array[5].Value = model.Title;
			array[6].Value = model.ZhaiYao;
			array[7].Value = model.Content;
			array[8].Value = model.Author;
			array[9].Value = model.AddTime;
			array[10].Value = model.UpdateUser;
			array[11].Value = model.UpdateTime;
			array[12].Value = model.Sort;
			array[13].Value = model.IsPublish;
			array[14].Value = model.IsTop;
			array[15].Value = model.IsSlide;
			array[16].Value = model.IsShowECB;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x000191D4 File Offset: 0x000173D4
		public bool Update(ecb_news model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_news set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("CategoryId=@CategoryId,");
			stringBuilder.Append("ImgUrl=@ImgUrl,");
			stringBuilder.Append("Title=@Title,");
			stringBuilder.Append("ZhaiYao=@ZhaiYao,");
			stringBuilder.Append("Content=@Content,");
			stringBuilder.Append("Author=@Author,");
			stringBuilder.Append("AddTime=@AddTime,");
			stringBuilder.Append("UpdateUser=@UpdateUser,");
			stringBuilder.Append("UpdateTime=@UpdateTime,");
			stringBuilder.Append("Sort=@Sort,");
			stringBuilder.Append("IsPublish=@IsPublish,");
			stringBuilder.Append("IsTop=@IsTop,");
			stringBuilder.Append("IsSlide=@IsSlide,");
			stringBuilder.Append("IsShowECB=@IsShowECB");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CategoryId", SqlDbType.Int, 4),
				new SqlParameter("@ImgUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@Title", SqlDbType.NVarChar, 255),
				new SqlParameter("@ZhaiYao", SqlDbType.NVarChar, 255),
				new SqlParameter("@Content", SqlDbType.NVarChar, -1),
				new SqlParameter("@Author", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AddTime", SqlDbType.DateTime),
				new SqlParameter("@UpdateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@Sort", SqlDbType.Int, 4),
				new SqlParameter("@IsPublish", SqlDbType.Int, 4),
				new SqlParameter("@IsTop", SqlDbType.Int, 4),
				new SqlParameter("@IsSlide", SqlDbType.Int, 4),
				new SqlParameter("@IsShowECB", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.CategoryId;
			array[3].Value = model.ImgUrl;
			array[4].Value = model.Title;
			array[5].Value = model.ZhaiYao;
			array[6].Value = model.Content;
			array[7].Value = model.Author;
			array[8].Value = model.AddTime;
			array[9].Value = model.UpdateUser;
			array[10].Value = model.UpdateTime;
			array[11].Value = model.Sort;
			array[12].Value = model.IsPublish;
			array[13].Value = model.IsTop;
			array[14].Value = model.IsSlide;
			array[15].Value = model.IsShowECB;
			array[16].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00019550 File Offset: 0x00017750
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_news ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x000195C8 File Offset: 0x000177C8
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_news ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00019620 File Offset: 0x00017820
		public ecb_news GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,CategoryId,ImgUrl,Title,ZhaiYao,Content,Author,AddTime,UpdateUser,UpdateTime,Sort,IsPublish,IsTop,IsSlide,IsShowECB from ecb_news ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_news ecb_news = new ecb_news();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_news result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x000196D0 File Offset: 0x000178D0
		public ecb_news DataRowToModel(DataRow row)
		{
			ecb_news ecb_news = new ecb_news();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_news.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_news.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_news.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["CategoryId"] != null && row["CategoryId"].ToString() != "";
				if (flag5)
				{
					ecb_news.CategoryId = int.Parse(row["CategoryId"].ToString());
				}
				bool flag6 = row["ImgUrl"] != null;
				if (flag6)
				{
					ecb_news.ImgUrl = row["ImgUrl"].ToString();
				}
				bool flag7 = row["Title"] != null;
				if (flag7)
				{
					ecb_news.Title = row["Title"].ToString();
				}
				bool flag8 = row["ZhaiYao"] != null;
				if (flag8)
				{
					ecb_news.ZhaiYao = row["ZhaiYao"].ToString();
				}
				bool flag9 = row["Content"] != null;
				if (flag9)
				{
					ecb_news.Content = row["Content"].ToString();
				}
				bool flag10 = row["Author"] != null && row["Author"].ToString() != "";
				if (flag10)
				{
					ecb_news.Author = new Guid(row["Author"].ToString());
				}
				bool flag11 = row["AddTime"] != null && row["AddTime"].ToString() != "";
				if (flag11)
				{
					ecb_news.AddTime = DateTime.Parse(row["AddTime"].ToString());
				}
				bool flag12 = row["UpdateUser"] != null && row["UpdateUser"].ToString() != "";
				if (flag12)
				{
					ecb_news.UpdateUser = new Guid(row["UpdateUser"].ToString());
				}
				bool flag13 = row["UpdateTime"] != null && row["UpdateTime"].ToString() != "";
				if (flag13)
				{
					ecb_news.UpdateTime = new DateTime?(DateTime.Parse(row["UpdateTime"].ToString()));
				}
				bool flag14 = row["Sort"] != null && row["Sort"].ToString() != "";
				if (flag14)
				{
					ecb_news.Sort = int.Parse(row["Sort"].ToString());
				}
				bool flag15 = row["IsPublish"] != null && row["IsPublish"].ToString() != "";
				if (flag15)
				{
					ecb_news.IsPublish = int.Parse(row["IsPublish"].ToString());
				}
				bool flag16 = row["IsTop"] != null && row["IsTop"].ToString() != "";
				if (flag16)
				{
					ecb_news.IsTop = int.Parse(row["IsTop"].ToString());
				}
				bool flag17 = row["IsSlide"] != null && row["IsSlide"].ToString() != "";
				if (flag17)
				{
					ecb_news.IsSlide = int.Parse(row["IsSlide"].ToString());
				}
				bool flag18 = row["IsShowECB"] != null && row["IsShowECB"].ToString() != "";
				if (flag18)
				{
					ecb_news.IsShowECB = int.Parse(row["IsShowECB"].ToString());
				}
			}
			return ecb_news;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00019B84 File Offset: 0x00017D84
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,CategoryId,ImgUrl,Title,ZhaiYao,Content,Author,AddTime,UpdateUser,UpdateTime,Sort,IsPublish,IsTop,IsSlide,IsShowECB ");
			stringBuilder.Append(" FROM ecb_news ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00019BE8 File Offset: 0x00017DE8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,CategoryId,ImgUrl,Title,ZhaiYao,Content,Author,AddTime,UpdateUser,UpdateTime,Sort,IsPublish,IsTop,IsSlide,IsShowECB ");
			stringBuilder.Append(" FROM ecb_news ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00019C8C File Offset: 0x00017E8C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_news ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00019CFC File Offset: 0x00017EFC
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_news T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
