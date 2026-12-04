import * as fs from 'fs';
import path from 'path';

function barcodesEqual(newBarcode: string, oldBarcode: string): boolean {
    for (let i = 0; i < newBarcode.length; i++) {
        if (oldBarcode[i] != '?' && newBarcode[i] != '?') {
            if (newBarcode[i] != oldBarcode[i]) {
                return false;
            }
        }
    }
    return true;
}

const content: string = fs.readFileSync(path.join(import.meta.dirname, 'input.txt'), 'utf-8');
const lines: string[] = content.split(/\r?\n/);
let instruction_list: string[] = [];
let instruction_count: number = 0;

for (let i = 0; i < lines.length; i++) {
    instruction_list.push(lines[i].substring(0,1));
    for (let j = 1; j < lines[i].length; j++) {
        let possible_at_instruction_length: boolean = true;
        for (let k = 0; k < instruction_list[i].length; k++) {
            if (instruction_list[i].substring(k, k+1) == '?') {
                let prev_k_value = lines[i].substring(k, k+1)
                for (let l = 1; k+(instruction_list[i].length*l) < lines[i].length; l++) {
                    if (lines[i].substring(k+(instruction_list[i].length*l), k+(instruction_list[i].length*l)+1) != '?' && prev_k_value != '?') {
                        if (lines[i].substring(k+(instruction_list[i].length*l), k+(instruction_list[i].length*l)+1) != prev_k_value) {
                            possible_at_instruction_length = false;
                        }
                    }
                    if (lines[i].substring(k+(instruction_list[i].length*l),k+(instruction_list[i].length*l)+1) != '?') {
                        prev_k_value = lines[i].substring(k+(instruction_list[i].length*l),k+(instruction_list[i].length*l)+1)
                    }
                }
            }
        }
        if (!possible_at_instruction_length) {
            instruction_list[i] = instruction_list[i].concat(lines[i].substring(j,j+1));
            continue;
        }
        let temp_instruction: string = instruction_list[i].concat(instruction_list[i]);

        while (temp_instruction.length < lines[i].length) {
            temp_instruction = temp_instruction.concat(instruction_list[i]);
        }
        if (barcodesEqual(temp_instruction.substring(0,lines[i].length), lines[i])) {
            break;
        } else {
            instruction_list[i] = instruction_list[i].concat(lines[i].substring(j,j+1));
        }
    }
    instruction_count += instruction_list[i].length;
}
console.log(instruction_count);



