// swift Tools/frames.swift from the project root. Three cells per buildable Kind.
import AppKit

let bitmap = NSBitmapImageRep(bitmapDataPlanes:nil, pixelsWide:2000, pixelsHigh:2000,
    bitsPerSample:8, samplesPerPixel:4, hasAlpha:true, isPlanar:false,
    colorSpaceName:.deviceRGB, bytesPerRow:0, bitsPerPixel:0)!
NSGraphicsContext.current = NSGraphicsContext(bitmapImageRep:bitmap)
let ctx = NSGraphicsContext.current!.cgContext
ctx.translateBy(x:0,y:2000)
ctx.scaleBy(x:1,y:-1)
typealias P = CGPoint
func color(_ hex:Int) -> CGColor {
    CGColor(red:CGFloat(hex>>16)/255, green:CGFloat(hex>>8&255)/255, blue:CGFloat(hex&255)/255, alpha:1)
}
func beam(_ a:P,_ b:P,_ size:CGFloat=13,_ tint:Int=0xc37a3f) {
    for (width,offset,ink) in [(size+3,1.0,0x522d20),(size,0,0x884527),(size*0.68,-size*0.16,tint),(size*0.15,-size*0.39,0xffd68c)] {
        ctx.setStrokeColor(color(ink))
        ctx.setLineWidth(width)
        ctx.move(to:P(x:a.x,y:a.y+offset))
        ctx.addLine(to:P(x:b.x,y:b.y+offset))
        ctx.strokePath()
    }
    for p in [a,b] {
        ctx.setFillColor(color(0x573321))
        ctx.fillEllipse(in:CGRect(x:p.x-2,y:p.y-2,width:4,height:4))
    }
}
// Half-spans, wall height, ridge rise and siding. The mill tapers to its cap.
let plans:[(CGFloat,CGFloat,CGFloat,CGFloat,Int)] = [
    (72,101,76,45,0xa33729), (66,105,109,66,0xb03c2c), (99,63,61,12,0x957052),
    (105,64,92,55,0xd39844), (62,62,171,55,0xad3928), (76,89,102,62,0xe6a24d),
    (78,87,98,61,0xe7d4a3)]
for (kind,plan) in plans.enumerated() {
    let (a,b,h,r,paint)=plan
    for stage in 0...2 {
        let tile=kind*3+stage
        ctx.saveGState()
        ctx.translateBy(x:CGFloat(tile%5*400+200),y:CGFloat(tile/5*400+274))
        func at(_ u:CGFloat,_ v:CGFloat,_ z:CGFloat=0)->P {
            let taper:CGFloat = kind==4 ? 1-0.44*min(z/h,1) : 1
            return P(x:(u*a-v*b)*taper,y:(u*a+v*b)*taper/sqrt(3)-z)
        }
        let sides:[CGFloat]=[-1,1]
        for v in sides { beam(at(-1,v),at(1,v),19) }
        for i in 0...14 {
            let u=CGFloat(i)/7-1
            beam(at(u,-1,8),at(u,1,8),12,i%3==0 ? 0xb57740:0xd59951)
        }
        for u in sides { beam(at(u,-1,13),at(u,1,13)) }
        for v in sides { beam(at(-1,v,13),at(1,v,13)) }
        if stage>0 {
            for u in sides {
                for v in sides { beam(at(u,v,13),at(u,v,h),16) }
                beam(at(u,-1,h),at(u,1,h))
                beam(at(u,1,h-34),at(u,0.54,h),9)
            }
            if stage==2 {
                for i in 0..<18 {
                    let t=CGFloat(i)/9-0.94
                    let top=h-6-CGFloat(i%3)
                    if i<7 || i>11 { beam(at(1,t,16),at(1,t,top),10,paint) }
                    if i<6 || i>10 { beam(at(t,1,16),at(t,1,top),10,paint) }
                    else { beam(at(t,1,16),at(t,1,h*0.44),10,paint) }
                }
            }
            for v in sides {
                beam(at(0,v,13),at(0,v,h))
                beam(at(-1,v,h),at(1,v,h))
            }
            for u:CGFloat in [-1,0,1] {
                for v in sides { beam(at(u,v*1.08,h-4),at(u,0,h+r),12) }
            }
            beam(at(-1.06,0,h+r),at(1.06,0,h+r))
            if stage==2 {
                for i in -8...5 {
                    let v=CGFloat(i)/8
                    beam(at(-1.07,v,h+r*(1-abs(v))+5),at(1.07,v,h+r*(1-abs(v))+5),12,
                         i%3==0 ? 0x806044:0x9e794d)
                }
            }
        }
        ctx.restoreGState()
    }
}
try bitmap.representation(using:.png,properties:[:])!.write(to:URL(fileURLWithPath:"Assets/Resources/Frames.png"))
