using System;
using System.Linq;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Runtime.InteropServices;

namespace Ritmo {
    partial class Desktop {
        // Windows can reorder a non-activating tool window while showing or dragging it.
        // Keep any such request at HWND_BOTTOM. Leave moves with SWP_NOZORDER alone.
        [StructLayout(LayoutKind.Sequential)]
        struct WindowPosition { public IntPtr window,after; public int x,y,cx,cy; public uint flags; }
        static IntPtr KeepOnDesktop(IntPtr hwnd,int message,IntPtr wParam,IntPtr lParam,ref bool handled) {
            const int WM_WINDOWPOSCHANGING=0x46, WM_MOUSEACTIVATE=0x21;
            if(message==WM_MOUSEACTIVATE) {handled=true;return new IntPtr(3);}
            if(message==WM_WINDOWPOSCHANGING && lParam!=IntPtr.Zero) {
                var pos=(WindowPosition)Marshal.PtrToStructure(lParam,typeof(WindowPosition));
                if((pos.flags&4)==0) {
                    pos.after=new IntPtr(1);
                    pos.flags|=0x10;
                    Marshal.StructureToPtr(pos,lParam,false);
                }
            }
            return IntPtr.Zero;
        }

        const int DefaultColumn=118;
        sealed class TitleLayout {
            public string Lines;
            public double Width;
            static readonly Typeface Face=new Typeface("Segoe UI");
            static double Measure(string text,int size) {
                return new FormattedText(text,Locale.Culture,FlowDirection.LeftToRight,Face,size,Brushes.White,1.0).WidthIncludingTrailingWhitespace;
            }
            public TitleLayout(string name,int size) {
                Lines=name;
                Width=Measure(name,size);
                if(Width<=145)return;
                // Prefer a word boundary near the midpoint. A single long word may
                // break at a text element, never in the middle of a surrogate pair.
                var offsets=StringInfo.ParseCombiningCharacters(name);
                double best=double.MaxValue;
                for(int j=1;j<offsets.Length;j++) {
                    int k=offsets[j];
                    var left=name.Substring(0,k);
                    var right=name.Substring(k);
                    bool word=char.IsWhiteSpace(name[k-1]) || name[k-1]=='-';
                    double length=Math.Max(Measure(left,size),Measure(right,size));
                    double score=length+(word?0:2*size);
                    if(score>=best)continue;
                    best=score;
                    Width=length;
                    Lines=left+"\n"+right;
                }
                Width=Math.Max(Width,132);
            }
            public FrameworkElement Label(string name,int size,string color) {
                var label=T(Lines,size,color);
                label.TextTrimming=TextTrimming.None;
                label.TextWrapping=TextWrapping.NoWrap;
                label.FontFamily=Face.FontFamily;
                var view=new Viewbox {Child=label,StretchDirection=StretchDirection.DownOnly,
                    HorizontalAlignment=HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Center,ToolTip=name};
                return M(view,0,3,8,3);
            }
        }
    }
}
