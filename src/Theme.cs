using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using System.Reflection;

public partial class App {
    static Color ink=Color.FromArgb(17,21,26),panel=Color.FromArgb(24,30,37),olive=Color.FromArgb(40,50,62),orange=Color.FromArgb(255,144,72),paper=Color.FromArgb(240,244,248),muted=Color.FromArgb(170,184,199);
    readonly Image art=Image.FromStream(Assembly.GetExecutingAssembly().GetManifestResourceStream("dusk.png"));
    readonly ToolTip tips=new ToolTip();
    int mainWidth;
    static GraphicsPath Round(RectangleF r,float radius){
        var path=new GraphicsPath();float d=2*radius;
        path.AddArc(r.Left,r.Top,d,d,180,90);path.AddArc(r.Right-d,r.Top,d,d,270,90);
        path.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);path.AddArc(r.Left,r.Bottom-d,d,d,90,90);path.CloseFigure();return path;
    }
    class ActionButton:Button{
        public bool Primary,Selected;
        public float Zoom;
        public int Glyph=-1;
        bool hover;
        public ActionButton(){DoubleBuffered=true;FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;UseVisualStyleBackColor=false;}
        protected override void OnMouseEnter(EventArgs e){hover=true;Invalidate();base.OnMouseEnter(e);}
        protected override void OnMouseLeave(EventArgs e){hover=false;Invalidate();base.OnMouseLeave(e);}
        protected override void OnPaint(PaintEventArgs e){
            var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
            bool menu=Glyph>=0;
            g.Clear(menu?panel:ink);
            var fill=menu?(Selected?Color.FromArgb(58,45,38):hover?olive:panel):(Primary?(hover?Color.FromArgb(255,165,99):orange):(hover?Color.FromArgb(69,83,59):olive));
            var color=!Enabled?Color.Gray:menu?(Selected?orange:hover?paper:muted):Primary?ink:paper;
            using(var path=Round(new RectangleF(1,1,Width-2,Height-2),7*Zoom))
            using(var brush=new SolidBrush(fill)){
                g.FillPath(brush,path);
                if(Focused&&ShowFocusCues)g.DrawPath(Pens.White,path);
            }
            int x=(int)(Zoom*44);
            if(menu){
                var state=g.Save();g.TranslateTransform(14*Zoom,Height/2-9*Zoom);g.ScaleTransform(Zoom,Zoom);
                using(var pen=new Pen(color,1.6f){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round}){
                    switch(Glyph){
                        case 0:g.DrawLines(pen,new[]{new Point(1,8),new Point(9,1),new Point(17,8),new Point(16,8),new Point(16,16),new Point(2,16),new Point(2,8)});g.DrawLine(pen,9,16,9,11);break;
                        case 1:g.DrawPolygon(pen,new[]{new Point(4,1),new Point(16,9),new Point(4,17)});break;
                        case 2:for(int y=2;y<16;y+=8){g.DrawRectangle(pen,1,y,16,6);g.DrawLine(pen,4,y+3,5,y+3);}break;
                        case 3:for(int i=0;i<3;i++){int y=3+6*i,k=i==1?11:5;g.DrawLine(pen,1,y,k-2,y);g.DrawEllipse(pen,k-2,y-2,4,4);g.DrawLine(pen,k+2,y,17,y);}break;
                        case 4:g.DrawPolygon(pen,new[]{new Point(1,4),new Point(6,1),new Point(12,4),new Point(17,1),new Point(17,14),new Point(12,17),new Point(6,14),new Point(1,17)});g.DrawLine(pen,6,2,6,14);g.DrawLine(pen,12,4,12,16);break;
                        case 5:g.DrawEllipse(pen,4,1,7,7);g.DrawArc(pen,1,11,13,11,180,180);g.DrawArc(pen,9,2,7,7,-70,140);g.DrawArc(pen,11,11,6,9,-90,90);break;
                        case 6:g.DrawEllipse(pen,1,12,5,4);g.DrawEllipse(pen,11,10,5,4);g.DrawLines(pen,new[]{new Point(6,14),new Point(6,4),new Point(16,1),new Point(16,12)});break;
                        case 7:g.DrawRectangle(pen,2,6,12,8);g.DrawLine(pen,5,2,5,6);g.DrawLine(pen,11,2,11,6);g.DrawLine(pen,8,14,8,17);break;
                        case 8:g.DrawEllipse(pen,1,1,16,16);g.DrawLines(pen,new[]{new Point(5,9),new Point(8,12),new Point(13,6)});break;
                        case 9:g.DrawEllipse(pen,3,3,12,12);g.DrawEllipse(pen,7,7,4,4);for(int i=0;i<8;i++){g.TranslateTransform(9,9);g.RotateTransform(45);g.TranslateTransform(-9,-9);g.DrawLine(pen,9,1,9,3);}break;
                        case 10:g.DrawLines(pen,new[]{new Point(1,9),new Point(5,9),new Point(8,2),new Point(11,16),new Point(14,9),new Point(17,9)});break;
                        default:g.DrawEllipse(pen,1,1,16,16);g.DrawArc(pen,6,4,6,6,190,240);g.DrawLine(pen,9,10,9,11);g.DrawLine(pen,9,14,9,14.4f);break;
                    }
                }
                g.Restore(state);
            }
            var rect=menu?new Rectangle(x,0,Width-x-3,Height):ClientRectangle;
            TextRenderer.DrawText(g,Text,Font,rect,color,TextFormatFlags.NoPrefix|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|(menu?TextFormatFlags.Left:TextFormatFlags.HorizontalCenter|TextFormatFlags.WordBreak));
        }
    }
    Button Btn(string title,Action click,bool primary=false){
        var b=new ActionButton{Text=title,Primary=primary,Zoom=scale,Width=U(229),Height=U(44),Cursor=Cursors.Hand,
            Font=new Font(Font,FontStyle.Bold),Margin=new Padding(U(5))};
        b.AccessibleName=title;tips.SetToolTip(b,title);
        b.Click+=(s,e)=>Safe(click);return b;
    }
    void LayoutRows(){
        if(body.ClientSize.Width<80)return;
        int available=body.ClientSize.Width-body.Padding.Horizontal-U(12)-SystemInformation.VerticalScrollBarWidth;
        mainWidth=Math.Max(U(165),available);
        body.SuspendLayout();
        foreach(Control item in body.Controls){
            if(item is Label){item.MinimumSize=new Size(mainWidth,0);item.MaximumSize=new Size(mainWidth,0);}
            else{
                item.Width=(item.Tag as string)=="pair"&&mainWidth>=U(490)?(mainWidth-U(10))/2:mainWidth;
                if(item is CheckBox || item is ActionButton){
                    int reserve=U(item is CheckBox?38:24);
                    var size=TextRenderer.MeasureText(item.Text,item.Font,new Size(Math.Max(1,item.Width-reserve),Int32.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix);
                    item.Height=Math.Max(U(item is CheckBox?34:44),size.Height+U(14));
                }
                if(item is PictureBox)item.Height=Math.Min(U(180),Math.Max(U(110),item.Width/4));
            }
        }
        body.ResumeLayout();
    }
    void Row(params Control[] controls){
        foreach(var c in controls){
            c.Tag=controls.Length>1?"pair":"wide";
            if(!(c is Button)){
                c.Margin=new Padding(U(5),U(10),U(5),U(10));
                if(c is CheckBox){c.AutoSize=false;((CheckBox)c).UseMnemonic=false;}
                c.BackColor=c is CheckBox?ink:olive;c.ForeColor=paper;
                if(c is ComboBox)((ComboBox)c).FlatStyle=FlatStyle.Flat;
                if(c is TextBox)((TextBox)c).BorderStyle=BorderStyle.FixedSingle;
            }
            body.Controls.Add(c);
        }
        body.SetFlowBreak(controls.Last(),true);LayoutRows();
    }
    void Line(string text,bool heading=false,Label label=null){
        var l=label??new Label();
        l.Text=text;l.AutoSize=true;l.UseMnemonic=false;
        l.ForeColor=heading?paper:muted;l.Margin=new Padding(U(5),U(heading?6:9),0,U(heading?13:5));
        if(label==null)l.Font=new Font(Font.FontFamily,heading?21:10,heading?FontStyle.Bold:FontStyle.Regular);
        body.Controls.Add(l);body.SetFlowBreak(l,true);LayoutRows();
    }
    void Section(string title){
        Line(title);var l=(Label)body.Controls[body.Controls.Count-1];l.ForeColor=paper;l.Font=new Font(Font,FontStyle.Bold);l.Margin=new Padding(U(5),U(17),0,U(5));
    }
    void Page(string title){
        var old=body.Controls.Cast<Control>().ToArray();
        body.Controls.Clear();
        foreach(var c in old)if(c is Button||c is PictureBox||c is Label&&c!=gameStatus&&c!=live&&c!=signal&&c!=players&&c!=stats&&c!=serverDetail&&c!=summary&&c!=resultLine)c.Dispose();
        body.AutoScrollPosition=Point.Empty;
        foreach(var b in nav.Controls.OfType<ActionButton>()){b.Selected=(string)b.Tag==title;b.Invalidate();}
        if(!String.IsNullOrEmpty(title)&&title!="Start"&&title!="Twoja gra"&&title!="Dołącz do gry"&&title!="Serwer znajomych")Line(title,true);
    }
    void Banner(string title,string eyebrow,bool large){
        var picture=new PictureBox{Height=U(large?218:154),Margin=new Padding(U(5),U(6),U(5),U(12)),BackColor=ink};
        picture.Paint+=(s,e)=>{
            var g=e.Graphics;var rect=picture.ClientRectangle;
            if(rect.Width<20)return;
            var state=g.Save();g.SmoothingMode=SmoothingMode.AntiAlias;g.InterpolationMode=InterpolationMode.HighQualityBicubic;
            using(var clip=Round(rect,U(12)))g.SetClip(clip);
            float ratio=Math.Max((float)rect.Width/art.Width,(float)rect.Height/art.Height);
            float w=art.Width*ratio,h=art.Height*ratio;
            g.DrawImage(art,(rect.Width-w)*0.55f,(rect.Height-h)*0.14f,w,h);
            using(var fade=new LinearGradientBrush(rect,Color.FromArgb(212,9,16,23),Color.Transparent,0f)){
                fade.Blend=new Blend{Positions=new[]{0f,0.36f,0.71f,1f},Factors=new[]{0f,0.22f,1f,1f}};g.FillRectangle(fade,rect);
            }
            float size=Math.Min(large?29f:23f,rect.Width/scale/23f);
            using(var big=new Font(Font.FontFamily,size,FontStyle.Bold))
            using(var small=new Font(Font.FontFamily,8.5f,FontStyle.Bold))
            using(var accent=new SolidBrush(orange)){
                float top=rect.Height*0.50f;
                g.FillRectangle(accent,U(30),top-U(25),U(20),U(3));
                g.DrawString(eyebrow,small,accent,U(57),top-U(32));
                g.DrawString(title,big,Brushes.White,U(26),top-U(10));
            }
            g.Restore(state);
        };
        Row(picture);
    }
    void NavGroup(string text){
        nav.Controls.Add(new Label{Text=text,ForeColor=Color.FromArgb(132,149,166),Font=new Font(Font.FontFamily,8,FontStyle.Bold),AutoSize=false,Height=U(27),Width=U(162),Padding=new Padding(U(14),U(7),0,0),Margin=new Padding(0,U(4),0,0)});
    }
    void MenuItemButton(string text,Action open,string page=null){
        var b=(ActionButton)Btn(text,open);b.Width=nav.Width-nav.Padding.Horizontal-SystemInformation.VerticalScrollBarWidth;b.Height=U(37);
        b.Glyph=nav.Controls.OfType<ActionButton>().Count();b.Tag=page??text;b.Margin=new Padding(0,U(1),0,U(1));b.Font=new Font(Font.FontFamily,9.5f,FontStyle.Regular);
        nav.Controls.Add(b);
    }
    void Chrome(){
        var area=Screen.PrimaryScreen.WorkingArea;
        Size=new Size(Math.Min(U(1040),area.Width-16),Math.Min(U(704),area.Height-16));
        MinimumSize=new Size(Math.Min(area.Width,U(620)),Math.Min(area.Height,U(420)));
        nav.Dock=DockStyle.Left;nav.Width=U(198);nav.BackColor=panel;nav.Padding=new Padding(U(12),U(8),0,U(8));
        nav.FlowDirection=FlowDirection.TopDown;nav.WrapContents=false;nav.AutoScroll=true;
        var logo=new PictureBox{Width=U(180),Height=U(57),Margin=Padding.Empty};
        logo.Paint+=(o,e)=>{
            var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
            using(var pen=new Pen(orange,2*scale))
            using(var word=new Font(Font.FontFamily,15,FontStyle.Bold)){
                g.DrawEllipse(pen,U(14),U(16),U(24),U(24));
                g.DrawLine(pen,U(26),U(12),U(26),U(22));g.DrawLine(pen,U(26),U(34),U(26),U(44));
                g.DrawLine(pen,U(10),U(28),U(20),U(28));g.DrawLine(pen,U(32),U(28),U(42),U(28));
                g.DrawString("Friends",word,Brushes.White,U(49),U(15));
            }
        };
        nav.Controls.Add(logo);
        body.Dock=DockStyle.Fill;body.Padding=new Padding(U(14),U(10),U(4),U(16));body.AutoScroll=true;
        status.Dock=DockStyle.Bottom;status.Height=U(43);status.BackColor=Color.FromArgb(12,16,21);status.ForeColor=muted;status.Font=new Font(Font.FontFamily,9);status.Padding=new Padding(U(22),0,U(12),0);status.TextAlign=ContentAlignment.MiddleLeft;status.AutoEllipsis=true;
        var footer=new Panel{Dock=DockStyle.Bottom,Height=status.Height,BackColor=status.BackColor};
        status.Dock=DockStyle.Fill;
        clientIndicator.Dock=DockStyle.Right;clientIndicator.Width=U(198);clientIndicator.AutoEllipsis=true;
        clientIndicator.Font=status.Font;clientIndicator.TextAlign=ContentAlignment.MiddleCenter;
        clientIndicator.Text="Sprawdzam grę…";clientIndicator.ForeColor=muted;
        footer.Controls.Add(status);footer.Controls.Add(clientIndicator);
        Controls.Add(body);Controls.Add(nav);Controls.Add(footer);
        NavGroup("ROZGRYWKA");MenuItemButton("Start",Home);MenuItemButton("Graj",Join,"Dołącz do gry");MenuItemButton("Hostuj serwer",Host,"Serwer znajomych");
        NavGroup("SERWER");MenuItemButton("Tryby gry",Settings,"Profil serwera");MenuItemButton("Mapy",Maps);MenuItemButton("Gracze",PlayersPage);MenuItemButton("Muzyka i efekty",Music);MenuItemButton("Pluginy",Plugins);
        NavGroup("APLIKACJA");MenuItemButton("Stan i naprawa",Components,"Stan składników");MenuItemButton("Ustawienia",Wizard,"Twoja gra");MenuItemButton("Diagnostyka",Diagnostics);MenuItemButton("Instrukcja",()=>Guide(0));
        body.ClientSizeChanged+=(s,e)=>LayoutRows();FormClosed+=(s,e)=>{art.Dispose();tips.Dispose();};
        KeyPreview=true;KeyDown+=(s,e)=>{if(e.KeyCode==Keys.F1&&!busy){e.Handled=true;Guide(0);}};
    }
}
