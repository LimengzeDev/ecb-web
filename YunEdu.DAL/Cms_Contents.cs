using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000009 RID: 9
	public class Cms_Contents
	{
		// Token: 0x06000068 RID: 104 RVA: 0x0000A3D0 File Offset: 0x000093D0
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("ColumnID", "Cms_Contents");
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000A3F4 File Offset: 0x000093F4
		public bool Exists(Guid ContentId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ContentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ContentId;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_Cms_Contents_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000A458 File Offset: 0x00009458
		public bool Add(Cms_Contents model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ContentTitle", SqlDbType.VarChar, 200),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ContentText", SqlDbType.Text),
				new SqlParameter("@ContentFrom", SqlDbType.VarChar, 200),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@IsPublished", SqlDbType.Bit, 1),
				new SqlParameter("@IsPrivate", SqlDbType.Bit, 1),
				new SqlParameter("@IsDeleted", SqlDbType.Bit, 1),
				new SqlParameter("@IsTop", SqlDbType.Bit, 1),
				new SqlParameter("@ContentStyle", SqlDbType.VarChar, 20),
				new SqlParameter("@ContentType", SqlDbType.VarChar, 20),
				new SqlParameter("@IsElite", SqlDbType.Bit, 1),
				new SqlParameter("@IsPicture", SqlDbType.Bit, 1),
				new SqlParameter("@PictureUrl", SqlDbType.VarChar, 400),
				new SqlParameter("@IsLink", SqlDbType.Bit, 1),
				new SqlParameter("@Summary", SqlDbType.Text),
				new SqlParameter("@ContentPostDate", SqlDbType.DateTime),
				new SqlParameter("@ContentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ForumId", SqlDbType.Int, 4),
				new SqlParameter("@TopicId", SqlDbType.Int, 4),
				new SqlParameter("@IsNews", SqlDbType.Bit, 1),
				new SqlParameter("@TagIds", SqlDbType.VarChar, 200),
				new SqlParameter("@ColorIndex", SqlDbType.Int, 4),
				new SqlParameter("@IsComment", SqlDbType.Bit, 1),
				new SqlParameter("@IsShowVote", SqlDbType.Bit, 1),
				new SqlParameter("@IsFlexPaper", SqlDbType.Bit, 1),
				new SqlParameter("@IsSource", SqlDbType.Bit, 1),
				new SqlParameter("@contentUpdateDate", SqlDbType.DateTime),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 200),
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier)
			};
			array[0].Value = model.ContentTitle;
			array[1].Value = model.UserId;
			array[2].Value = model.ContentText;
			array[3].Value = model.ContentFrom;
			array[4].Value = model.ColumnID;
			array[5].Value = model.IsPublished;
			array[6].Value = model.IsPrivate;
			array[7].Value = model.IsDeleted;
			array[8].Value = model.IsTop;
			array[9].Value = model.ContentStyle;
			array[10].Value = model.ContentType;
			array[11].Value = model.IsElite;
			array[12].Value = model.IsPicture;
			array[13].Value = model.PictureUrl;
			array[14].Value = model.IsLink;
			array[15].Value = model.Summary;
			array[16].Value = model.ContentPostDate;
			array[17].Value = model.ContentId;
			array[18].Value = model.ForumId;
			array[19].Value = model.TopicId;
			array[20].Value = model.IsNews;
			array[21].Value = model.TagIds;
			array[22].Value = model.ColorIndex;
			array[23].Value = model.IsComment;
			array[24].Value = model.IsShowVote;
			array[25].Value = model.IsFlexPaper;
			array[26].Value = model.IsSource;
			array[27].Value = model.contentUpdateDate;
			array[28].Value = model.ColumnPath;
			array[29].Value = model.ApplicationId;
			int num;
			DbHelperSQL.RunProcedure("up_Cms_Contents_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x0000A8D0 File Offset: 0x000098D0
		public bool Update(Cms_Contents model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ContentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ContentTitle", SqlDbType.VarChar, 200),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ContentText", SqlDbType.Text),
				new SqlParameter("@ContentFrom", SqlDbType.VarChar, 200),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@IsPublished", SqlDbType.Bit, 1),
				new SqlParameter("@IsPrivate", SqlDbType.Bit, 1),
				new SqlParameter("@IsDeleted", SqlDbType.Bit, 1),
				new SqlParameter("@IsTop", SqlDbType.Bit, 1),
				new SqlParameter("@ContentStyle", SqlDbType.VarChar, 20),
				new SqlParameter("@ContentType", SqlDbType.VarChar, 20),
				new SqlParameter("@ContentViews", SqlDbType.Int, 4),
				new SqlParameter("@IsPicture", SqlDbType.Bit, 1),
				new SqlParameter("@PictureUrl", SqlDbType.VarChar, 400),
				new SqlParameter("@IsElite", SqlDbType.Bit, 1),
				new SqlParameter("@IsNews", SqlDbType.Bit, 1),
				new SqlParameter("@IsLink", SqlDbType.Bit, 1),
				new SqlParameter("@Summary", SqlDbType.Text),
				new SqlParameter("@ContentPostDate", SqlDbType.DateTime),
				new SqlParameter("@ContentAgrees", SqlDbType.Int, 4),
				new SqlParameter("@ContentAgainsts", SqlDbType.Int, 4),
				new SqlParameter("@ForumId", SqlDbType.Int, 4),
				new SqlParameter("@TopicId", SqlDbType.Int, 4),
				new SqlParameter("@BaiduRank", SqlDbType.Int, 4),
				new SqlParameter("@GoogleRank", SqlDbType.Int, 4),
				new SqlParameter("@TagIds", SqlDbType.VarChar, 200),
				new SqlParameter("@ColorIndex", SqlDbType.Int, 4),
				new SqlParameter("@IsComment", SqlDbType.Bit, 1),
				new SqlParameter("@IsShowVote", SqlDbType.Bit, 1),
				new SqlParameter("@IsFlexPaper", SqlDbType.Bit, 1),
				new SqlParameter("@IsSource", SqlDbType.Bit, 1),
				new SqlParameter("@contentUpdateDate", SqlDbType.DateTime),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 200),
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier)
			};
			array[0].Value = model.ContentId;
			array[1].Value = model.ContentTitle;
			array[2].Value = model.UserId;
			array[3].Value = model.ContentText;
			array[4].Value = model.ContentFrom;
			array[5].Value = model.ColumnID;
			array[6].Value = model.IsPublished;
			array[7].Value = model.IsPrivate;
			array[8].Value = model.IsDeleted;
			array[9].Value = model.IsTop;
			array[10].Value = model.ContentStyle;
			array[11].Value = model.ContentType;
			array[12].Value = model.ContentViews;
			array[13].Value = model.IsPicture;
			array[14].Value = model.PictureUrl;
			array[15].Value = model.IsElite;
			array[16].Value = model.IsNews;
			array[17].Value = model.IsLink;
			array[18].Value = model.Summary;
			array[19].Value = model.ContentPostDate;
			array[20].Value = model.ContentAgrees;
			array[21].Value = model.ContentAgainsts;
			array[22].Value = model.ForumId;
			array[23].Value = model.TopicId;
			array[24].Value = model.BaiduRank;
			array[25].Value = model.GoogleRank;
			array[26].Value = model.TagIds;
			array[27].Value = model.ColorIndex;
			array[28].Value = model.IsComment;
			array[29].Value = model.IsShowVote;
			array[30].Value = model.IsFlexPaper;
			array[31].Value = model.IsSource;
			array[32].Value = model.contentUpdateDate;
			array[33].Value = model.ColumnPath;
			array[34].Value = model.ApplicationId;
			int num;
			DbHelperSQL.RunProcedure("up_Cms_Contents_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x0000AE00 File Offset: 0x00009E00
		public bool Delete(Guid ContentId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ContentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ContentId;
			DbHelperSQL.RunProcedure("UP_Cms_Contents_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000AE60 File Offset: 0x00009E60
		public Cms_Contents GetModel(Guid ContentId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ContentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ContentId;
			Cms_Contents cms_Contents = new Cms_Contents();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_Cms_Contents_GetModel", array, "ds", null);
			Cms_Contents result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000AEFC File Offset: 0x00009EFC
		public Cms_Contents DataRowToModel(DataRow row)
		{
			Cms_Contents cms_Contents = new Cms_Contents();
			if (row != null)
			{
				if (row["ContentId"] != null && row["ContentId"].ToString() != "")
				{
					cms_Contents.ContentId = new Guid(row["ContentId"].ToString());
				}
				if (row["ContentTitle"] != null)
				{
					cms_Contents.ContentTitle = row["ContentTitle"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					cms_Contents.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["ContentPostDate"] != null && row["ContentPostDate"].ToString() != "")
				{
					cms_Contents.ContentPostDate = DateTime.Parse(row["ContentPostDate"].ToString());
				}
				if (row["ContentText"] != null)
				{
					cms_Contents.ContentText = row["ContentText"].ToString();
				}
				if (row["ContentFrom"] != null)
				{
					cms_Contents.ContentFrom = row["ContentFrom"].ToString();
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					cms_Contents.ColumnID = int.Parse(row["ColumnID"].ToString());
				}
				if (row["IsPublished"] != null && row["IsPublished"].ToString() != "")
				{
					if (row["IsPublished"].ToString() == "1" || row["IsPublished"].ToString().ToLower() == "true")
					{
						cms_Contents.IsPublished = true;
					}
					else
					{
						cms_Contents.IsPublished = false;
					}
				}
				if (row["IsPrivate"] != null && row["IsPrivate"].ToString() != "")
				{
					if (row["IsPrivate"].ToString() == "1" || row["IsPrivate"].ToString().ToLower() == "true")
					{
						cms_Contents.IsPrivate = true;
					}
					else
					{
						cms_Contents.IsPrivate = false;
					}
				}
				if (row["IsDeleted"] != null && row["IsDeleted"].ToString() != "")
				{
					if (row["IsDeleted"].ToString() == "1" || row["IsDeleted"].ToString().ToLower() == "true")
					{
						cms_Contents.IsDeleted = true;
					}
					else
					{
						cms_Contents.IsDeleted = false;
					}
				}
				if (row["IsTop"] != null && row["IsTop"].ToString() != "")
				{
					if (row["IsTop"].ToString() == "1" || row["IsTop"].ToString().ToLower() == "true")
					{
						cms_Contents.IsTop = true;
					}
					else
					{
						cms_Contents.IsTop = false;
					}
				}
				if (row["ContentStyle"] != null)
				{
					cms_Contents.ContentStyle = row["ContentStyle"].ToString();
				}
				if (row["ContentType"] != null)
				{
					cms_Contents.ContentType = row["ContentType"].ToString();
				}
				if (row["ContentViews"] != null && row["ContentViews"].ToString() != "")
				{
					cms_Contents.ContentViews = int.Parse(row["ContentViews"].ToString());
				}
				if (row["ApplicationId"] != null && row["ApplicationId"].ToString() != "")
				{
					cms_Contents.ApplicationId = new Guid(row["ApplicationId"].ToString());
				}
				if (row["IsElite"] != null && row["IsElite"].ToString() != "")
				{
					if (row["IsElite"].ToString() == "1" || row["IsElite"].ToString().ToLower() == "true")
					{
						cms_Contents.IsElite = true;
					}
					else
					{
						cms_Contents.IsElite = false;
					}
				}
				if (row["IsPicture"] != null && row["IsPicture"].ToString() != "")
				{
					if (row["IsPicture"].ToString() == "1" || row["IsPicture"].ToString().ToLower() == "true")
					{
						cms_Contents.IsPicture = true;
					}
					else
					{
						cms_Contents.IsPicture = false;
					}
				}
				if (row["PictureUrl"] != null)
				{
					cms_Contents.PictureUrl = row["PictureUrl"].ToString();
				}
				if (row["IsNews"] != null && row["IsNews"].ToString() != "")
				{
					if (row["IsNews"].ToString() == "1" || row["IsNews"].ToString().ToLower() == "true")
					{
						cms_Contents.IsNews = true;
					}
					else
					{
						cms_Contents.IsNews = false;
					}
				}
				if (row["IsLink"] != null && row["IsLink"].ToString() != "")
				{
					if (row["IsLink"].ToString() == "1" || row["IsLink"].ToString().ToLower() == "true")
					{
						cms_Contents.IsLink = true;
					}
					else
					{
						cms_Contents.IsLink = false;
					}
				}
				if (row["Summary"] != null)
				{
					cms_Contents.Summary = row["Summary"].ToString();
				}
				if (row["ContentAgrees"] != null && row["ContentAgrees"].ToString() != "")
				{
					cms_Contents.ContentAgrees = int.Parse(row["ContentAgrees"].ToString());
				}
				if (row["ContentAgainsts"] != null && row["ContentAgainsts"].ToString() != "")
				{
					cms_Contents.ContentAgainsts = int.Parse(row["ContentAgainsts"].ToString());
				}
				if (row["ForumId"] != null && row["ForumId"].ToString() != "")
				{
					cms_Contents.ForumId = new int?(int.Parse(row["ForumId"].ToString()));
				}
				if (row["TopicId"] != null && row["TopicId"].ToString() != "")
				{
					cms_Contents.TopicId = new int?(int.Parse(row["TopicId"].ToString()));
				}
				if (row["BaiduRank"] != null && row["BaiduRank"].ToString() != "")
				{
					cms_Contents.BaiduRank = new int?(int.Parse(row["BaiduRank"].ToString()));
				}
				if (row["GoogleRank"] != null && row["GoogleRank"].ToString() != "")
				{
					cms_Contents.GoogleRank = new int?(int.Parse(row["GoogleRank"].ToString()));
				}
				if (row["TagIds"] != null)
				{
					cms_Contents.TagIds = row["TagIds"].ToString();
				}
				if (row["ColorIndex"] != null && row["ColorIndex"].ToString() != "")
				{
					cms_Contents.ColorIndex = new int?(int.Parse(row["ColorIndex"].ToString()));
				}
				if (row["IsComment"] != null && row["IsComment"].ToString() != "")
				{
					if (row["IsComment"].ToString() == "1" || row["IsComment"].ToString().ToLower() == "true")
					{
						cms_Contents.IsComment = true;
					}
					else
					{
						cms_Contents.IsComment = false;
					}
				}
				if (row["IsShowVote"] != null && row["IsShowVote"].ToString() != "")
				{
					if (row["IsShowVote"].ToString() == "1" || row["IsShowVote"].ToString().ToLower() == "true")
					{
						cms_Contents.IsShowVote = true;
					}
					else
					{
						cms_Contents.IsShowVote = false;
					}
				}
				if (row["IsFlexPaper"] != null && row["IsFlexPaper"].ToString() != "")
				{
					if (row["IsFlexPaper"].ToString() == "1" || row["IsFlexPaper"].ToString().ToLower() == "true")
					{
						cms_Contents.IsFlexPaper = true;
					}
					else
					{
						cms_Contents.IsFlexPaper = false;
					}
				}
				if (row["IsSource"] != null && row["IsSource"].ToString() != "")
				{
					if (row["IsSource"].ToString() == "1" || row["IsSource"].ToString().ToLower() == "true")
					{
						cms_Contents.IsSource = true;
					}
					else
					{
						cms_Contents.IsSource = false;
					}
				}
				if (row["contentUpdateDate"] != null && row["contentUpdateDate"].ToString() != "")
				{
					cms_Contents.contentUpdateDate = DateTime.Parse(row["contentUpdateDate"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					cms_Contents.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return cms_Contents;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000BBE0 File Offset: 0x0000ABE0
		public Cms_Contents DataRowToModel1(DataRow row)
		{
			Cms_Contents cms_Contents = new Cms_Contents();
			if (row != null)
			{
				if (row["ContentId"] != null && row["ContentId"].ToString() != "")
				{
					cms_Contents.ContentId = new Guid(row["ContentId"].ToString());
				}
				if (row["ContentTitle"] != null)
				{
					cms_Contents.ContentTitle = row["ContentTitle"].ToString();
				}
				if (row["ContentPostDate"] != null && row["ContentPostDate"].ToString() != "")
				{
					cms_Contents.ContentPostDate = DateTime.Parse(row["ContentPostDate"].ToString());
				}
			}
			return cms_Contents;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000BCD4 File Offset: 0x0000ACD4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ContentId,ContentTitle,UserId,ContentPostDate,ContentText,ContentFrom,ColumnID,IsPublished,IsPrivate,IsDeleted,IsTop,ContentStyle,ContentType,ContentViews,ApplicationId,IsElite,IsPicture,PictureUrl,IsNews,IsLink,Summary,ContentAgrees,ContentAgainsts,ForumId,TopicId,BaiduRank,GoogleRank,TagIds,ColorIndex,IsComment,IsShowVote,IsFlexPaper,IsSource,contentUpdateDate,ColumnPath ");
			stringBuilder.Append(" FROM Cms_Contents ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000BD3C File Offset: 0x0000AD3C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ContentId,ContentTitle,UserId,ContentPostDate,ContentText,ContentFrom,ColumnID,IsPublished,IsPrivate,IsDeleted,IsTop,ContentStyle,ContentType,ContentViews,ApplicationId,IsElite,IsPicture,PictureUrl,IsNews,IsLink,Summary,ContentAgrees,ContentAgainsts,ForumId,TopicId,BaiduRank,GoogleRank,TagIds,ColorIndex,IsComment,IsShowVote,IsFlexPaper,IsSource,contentUpdateDate,ColumnPath ");
			stringBuilder.Append(" FROM Cms_Contents ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000BDE8 File Offset: 0x0000ADE8
		public DataSet GetList(int Top, string fieldNames, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" " + fieldNames + " ");
			stringBuilder.Append(" FROM Cms_Contents ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000BEA0 File Offset: 0x0000AEA0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Cms_Contents ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000BF14 File Offset: 0x0000AF14
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.ColumnPath desc");
			}
			stringBuilder.Append(")AS Row, T.*  from Cms_Contents T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
