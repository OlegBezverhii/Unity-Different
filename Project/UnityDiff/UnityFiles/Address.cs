using System;
using System.Xml.Serialization;

namespace UnityDiff.UnityFiles
{
	// Token: 0x0200001D RID: 29
	public class Address
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000041CB File Offset: 0x000023CB
		// (set) Token: 0x060000BE RID: 190 RVA: 0x000041C2 File Offset: 0x000023C2
		[XmlAttribute]
		public string address { get; set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x000041DC File Offset: 0x000023DC
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x000041D3 File Offset: 0x000023D3
		[XmlAttribute]
		public string media { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x000041ED File Offset: 0x000023ED
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x000041E4 File Offset: 0x000023E4
		[XmlAttribute]
		public string nbTries { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x000041FE File Offset: 0x000023FE
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x000041F5 File Offset: 0x000023F5
		[XmlAttribute]
		public string timeout { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x0000420F File Offset: 0x0000240F
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00004206 File Offset: 0x00002406
		[XmlAttribute]
		public string highSpeed
		{
			get
			{
				return this._highSpeed;
			}
			set
			{
				this._highSpeed = value;
			}
		}

		// Token: 0x04000068 RID: 104
		private string _highSpeed = "";
	}
}
