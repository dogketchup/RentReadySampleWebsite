shader_type spatial;

uniform vec4 box_color : hint_color = vec4(0.0, 0.2, 0.8, 1.0); // Dark Blue
uniform vec4 line_color : hint_color = vec4(0.0, 0.0, 0.0, 1.0); // Black edges
uniform float line_thickness = 0.05; 

// We MUST pass the size of the box from C# so the shader knows where the limits are
uniform vec3 box_size = vec3(1.0, 1.0, 1.0); 

varying vec3 local_pos;

void vertex() {
    // Save the local 3D position of the vertex before it gets rendered
    local_pos = VERTEX;
}

void fragment() {
    // 1. Calculate how close the current pixel is to the outer boundaries of the box
    vec3 dist_to_edge = (box_size / 2.0) - abs(local_pos);

    // 2. step(a, b) returns 1.0 if b >= a. 
    // This flags an axis as '1.0' if the pixel is within the line_thickness of the boundary
    float e_x = step(dist_to_edge.x, line_thickness);
    float e_y = step(dist_to_edge.y, line_thickness);
    float e_z = step(dist_to_edge.z, line_thickness);

    // 3. A physical edge is where at least TWO faces meet.
    if (e_x + e_y + e_z >= 2.0) {
        ALBEDO = line_color.rgb;
    } else {
        ALBEDO = box_color.rgb;
    }
}