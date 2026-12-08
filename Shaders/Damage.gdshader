shader_type canvas_item;

uniform vec4 redColor = vec4(4, 1.2, 1, 1);
uniform bool isActive = true;

void fragment() {
    if (isActive) {
        COLOR *= redColor;
    }
}
