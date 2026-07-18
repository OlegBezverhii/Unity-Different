using System;
using System.Xml.Serialization;

namespace UnityDiff.UnityFiles
{
	// Token: 0x0200001E RID: 30
	public class ContentHeader
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00004233 File Offset: 0x00002433
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x0000422A File Offset: 0x0000242A
		[XmlAttribute]
		public string name { get; set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00004244 File Offset: 0x00002444
		// (set) Token: 0x060000CB RID: 203 RVA: 0x0000423B File Offset: 0x0000243B
		[XmlAttribute]
		public string version { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00004255 File Offset: 0x00002455
		// (set) Token: 0x060000CD RID: 205 RVA: 0x0000424C File Offset: 0x0000244C
		[XmlAttribute]
		public string dateTime { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00004266 File Offset: 0x00002466
		// (set) Token: 0x060000CF RID: 207 RVA: 0x0000425D File Offset: 0x0000245D
		[XmlAttribute]
		public string password { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00004277 File Offset: 0x00002477
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x0000426E File Offset: 0x0000246E
		[XmlAttribute]
		public string crypted { get; set; }

		// Token: 0x060000D3 RID: 211 RVA: 0x00004280 File Offset: 0x00002480
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"ContentHeader:",
				Environment.NewLine,
				"   name: ",
				this.name,
				Environment.NewLine,
				"   version: ",
				this.version,
				Environment.NewLine,
				"   dateTime: ",
				this.dateTime,
				Environment.NewLine,
				"   password: ",
				this.password,
				Environment.NewLine,
				"   crypted: ",
				this.crypted,
				Environment.NewLine
			});
		}
	}
}
