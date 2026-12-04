import * as fs from 'fs';
import path from 'path';
function barcodesEqual(newBarcode, oldBarcode) {
    for (let i = 0; i < newBarcode.length; i++) {
        if (oldBarcode[i] != '?' && newBarcode[i] != '?') {
            if (newBarcode[i] != oldBarcode[i]) {
                return false;
            }
        }
    }
    return true;
}
const content = fs.readFileSync(path.join(import.meta.dirname, 'input.txt'), 'utf-8');
const lines = content.split(/\r?\n/);
let letters_list = ['r', 'o', 'y', 'g', 'b', 'v'];
let instruction_list = [];
let instruction_count = 0;
for (let i = 0; i < lines.length; i++) {
    instruction_list.push(lines[i].substring(0, 1));
    console.log(instruction_list);
    let possible_at_instruction_length = true;
    for (let j = 1; j < lines[i].length; j++) {
        // Check if question marks being the same length will be valid
        for (let k = 0; k < instruction_list[i].length; k++) {
            if (instruction_list[i].substring(k, k + 1) == '?') {
                console.log(i, k);
                let prev_k_value = lines[i].substring((k + instruction_list[i].length), (k + instruction_list[i].length) + 1);
                console.log(i, k, prev_k_value);
                for (let l = 1; l < lines[i].length / instruction_list[i].length; l++) {
                    if (instruction_list[i].substring(k + (instruction_list[i].length * l), k + (instruction_list[i].length * l) + 1) != '?' && prev_k_value != '?') {
                        if (instruction_list[i].substring(k + (instruction_list[i].length * l), k + (instruction_list[i].length * l) + 1) != prev_k_value) {
                            possible_at_instruction_length = false;
                        }
                    }
                    prev_k_value = instruction_list[i].substring((k + instruction_list[i].length), (k + instruction_list[i].length) + 1);
                }
            }
        }
        if (!possible_at_instruction_length) {
            continue;
        }
        let temp_instruction = instruction_list[i].concat(instruction_list[i]);
        while (temp_instruction.length < lines[i].length) {
            temp_instruction = temp_instruction.concat(instruction_list[i]);
        }
        if (barcodesEqual(temp_instruction.substring(0, lines[i].length), lines[i])) {
            break;
        }
        else {
            instruction_list[i] = instruction_list[i].concat(lines[i].substring(j, j + 1));
        }
    }
    instruction_count += instruction_list[i].length;
}
console.log(instruction_list);
console.log(instruction_count);
//# sourceMappingURL=day4.js.map