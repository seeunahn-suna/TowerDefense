Shader "Faro Norte/Costa"
{
    Properties
    {
        _Arena ("Playa", Color) = (1, .83, .59, 1)
        _Tierra ("Roca", Color) = (.64, .42, .3, 1)
        _Camino ("Camino", Color) = (.86, .61, .39, 1)
        _Borde ("Borde", Color) = (1, .8, .49, 1)
        _Prado ("Prado", Color) = (.35, .68, .44, 1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Lambert
        struct Input { float3 worldPos; float4 color : COLOR; };
        fixed4 _Arena, _Tierra, _Camino, _Borde, _Prado;
        // R mide la distancia a la ruta, G la distancia a la costa y B varía el césped.
        void surf(Input i, inout SurfaceOutput o)
        {
            float camino = i.color.r * 2;
            float costa = i.color.g * 2 - 1;
            fixed3 hierba = _Prado.rgb * lerp(.86, 1.19, i.color.b);
            hierba *= 1 + .23 * (1 - smoothstep(1.17, 1.48, camino));
            fixed3 c = lerp(_Camino.rgb, _Borde.rgb, smoothstep(.76, .80, camino));
            c = lerp(c, _Tierra.rgb, smoothstep(.92, .97, camino));
            c = lerp(c, hierba, smoothstep(1.11, 1.17, camino));
            c = lerp(c, _Tierra.rgb, smoothstep(-.16, -.10, costa));
            c = lerp(c, _Arena.rgb, smoothstep(.03, .11, costa));
            o.Albedo = c;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
