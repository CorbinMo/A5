shader_type canvas_item;

uniform float TIME = 0.0;
uniform float wave_intensity = 0.06;
uniform vec4 color_start : source_color = vec4(1.0, 0.6, 0.2, 1.0);
uniform vec4 color_end : source_color = vec4(0.9, 0.1, 0.7, 0.9);

void fragment() {
    vec2 uv = UV;
    uv.x += sin(uv.y * 12.0 + TIME * 3.0) * wave_intensity;
    float t = clamp(uv.y, 0.0, 1.0);
    vec4 c = mix(color_start, color_end, t);
    COLOR = c;
}